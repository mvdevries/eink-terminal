using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Api.IntegrationTests.Platform;

[ClassDataSource<SharedDatabase>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(ManageSystemSettingsTests))]
public sealed class ManageSystemSettingsTests(SharedDatabase shared)
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    private App _app = null!;

    public enum ScreenState
    {
        Sleeping,
        NothingScheduled,
    }

    private TestDatabase Database => shared.Database;

    private ViewId ChosenViewId => _app.Views[0].Id;

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public async Task ResetAndSeedAsync()
    {
        await Database.ResetAsync();
        _app = App.CreateOk("screen-app", "Screen app", "1.0.0", "/apps/screen-app", JsonDocument.Parse("{}"), Source);
        _app.ReplaceViews([View.Create("main", "Main", Template.Full, "index.html")]);
        await Database.PersistAsync(_app);
    }

    [Test]
    [DisplayName("given existing views when choosing them for both states then the choices are stored")]
    public async Task GivenExistingViewsWhenChoosingThemForBothStatesThenTheChoicesAreStored()
    {
        var result = await UpdateAsync(ChosenViewId, ChosenViewId);
        var stored = await Database.QueryAsync(context => context.SystemSettings.AsNoTracking().SingleAsync());

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(stored.SleepScreenViewId).IsEqualTo(ChosenViewId);
        await Assert.That(stored.NothingScheduledScreenViewId).IsEqualTo(ChosenViewId);
    }

    [Test]
    [DisplayName("given an unknown view when choosing it for a state then the update fails with view not found and nothing is stored")]
    [Arguments(ScreenState.Sleeping)]
    [Arguments(ScreenState.NothingScheduled)]
    public async Task GivenAnUnknownViewWhenChoosingItForAStateThenTheUpdateFailsWithViewNotFoundAndNothingIsStored(ScreenState state)
    {
        var unknown = ViewId.New();

        var result = state == ScreenState.Sleeping
            ? await UpdateAsync(unknown, null)
            : await UpdateAsync(null, unknown);
        var count = await Database.QueryAsync(context => context.SystemSettings.CountAsync());

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.Invalid);
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.view_not_found");
        await Assert.That(count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given no chosen views when updating then the default screens are kept")]
    public async Task GivenNoChosenViewsWhenUpdatingThenTheDefaultScreensAreKept()
    {
        var result = await UpdateAsync(null, null);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.SleepScreenViewId).IsNull();
        await Assert.That(result.Value.NothingScheduledScreenViewId).IsNull();
        await Assert.That(result.Value.RetentionHours).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given a chosen view when its app is removed from the database then the choice falls back to the default")]
    public async Task GivenAChosenViewWhenItsAppIsRemovedFromTheDatabaseThenTheChoiceFallsBackToTheDefault()
    {
        await UpdateAsync(ChosenViewId, null);

        await RemoveAppAsync();
        var stored = await Database.QueryAsync(context => context.SystemSettings.AsNoTracking().SingleAsync());

        await Assert.That(stored.SleepScreenViewId).IsNull();
    }

    [Test]
    [DisplayName("given an app with a dutch translation when switching the display language then app and view names follow")]
    public async Task GivenAnAppWithADutchTranslationWhenSwitchingTheDisplayLanguageThenAppAndViewNamesFollow()
    {
        var translated = App.CreateOk("weather", "Weather", "1.0.0", "/apps/weather", JsonDocument.Parse(TranslatedManifest), Source);
        translated.ReplaceViews([View.Create("full", "Full screen", Template.Full, "index.html")]);
        await Database.PersistAsync(translated);

        await UpdateAsync(null, null, DisplayLanguages.Dutch);
        var dutch = await Database.QueryAsync(context => context.Apps.AsNoTracking().Include(app => app.Views).SingleAsync(app => app.Slug == "weather"));
        await UpdateAsync(null, null, DisplayLanguages.English);
        var english = await Database.QueryAsync(context => context.Apps.AsNoTracking().Include(app => app.Views).SingleAsync(app => app.Slug == "weather"));

        await Assert.That(dutch.Name).IsEqualTo("Weer");
        await Assert.That(dutch.Views[0].Name).IsEqualTo("Volledig scherm");
        await Assert.That(english.Name).IsEqualTo("Weather");
        await Assert.That(english.Views[0].Name).IsEqualTo("Full screen");
    }

    private const string TranslatedManifest = """
        {
          "name": "Weather",
          "views": [{ "key": "full", "name": "Full screen" }],
          "translations": { "nl": { "name": "Weer", "views": { "full": "Volledig scherm" } } }
        }
        """;

    private async Task<Result<SystemSettings>> UpdateAsync(
        ViewId? sleepScreenViewId,
        ViewId? nothingScheduledScreenViewId,
        string displayLanguage = DisplayLanguages.English)
    {
        await using var context = Database.CreateContext();
        var update = new SystemSettingsUpdate(60, 3600, 2, sleepScreenViewId, nothingScheduledScreenViewId, displayLanguage);
        return await new ManageSystemSettings(context).UpdateAsync(update, CancellationToken.None);
    }

    private async Task RemoveAppAsync()
    {
        await using var context = Database.CreateContext();
        var appId = _app.Id;
        var stored = await context.Apps.SingleAsync(app => app.Id == appId);
        context.Apps.Remove(stored);
        await context.SaveChangesAsync();
    }
}
