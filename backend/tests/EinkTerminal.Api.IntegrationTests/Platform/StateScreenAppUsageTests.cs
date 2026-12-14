using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Api.IntegrationTests.Platform;

[ClassDataSource<SharedDatabase>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(StateScreenAppUsageTests))]
public sealed class StateScreenAppUsageTests(SharedDatabase shared)
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    private TestDatabase Database => shared.Database;

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public Task ResetAsync() => Database.ResetAsync();

    [Test]
    [DisplayName("given an app chosen as sleep screen when deleting it then it is in use")]
    public async Task GivenAnAppChosenAsSleepScreenWhenDeletingItThenItIsInUse()
    {
        var app = await SeedAppAsync(chooseForSleep: true);

        var result = await DeleteAsync(app);
        var remaining = await Database.QueryAsync(context => context.Apps.CountAsync());

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.in_use");
        await Assert.That(remaining).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given an app that is not chosen when deleting it then it is removed")]
    public async Task GivenAnAppThatIsNotChosenWhenDeletingItThenItIsRemoved()
    {
        var app = await SeedAppAsync(chooseForSleep: false);

        var result = await DeleteAsync(app);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given an app chosen as sleep screen when listing apps then the choice counts as used in")]
    public async Task GivenAnAppChosenAsSleepScreenWhenListingAppsThenTheChoiceCountsAsUsedIn()
    {
        var app = await SeedAppAsync(chooseForSleep: true);

        var counts = await CountUsageAsync();

        await Assert.That(counts[app.Id]).IsEqualTo(1);
    }

    private async Task<App> SeedAppAsync(bool chooseForSleep)
    {
        var app = App.CreateOk("screen-app", "Screen app", "1.0.0", "/apps/screen-app", JsonDocument.Parse("{}"), Source);
        app.ReplaceViews([View.Create("main", "Main", Template.Full, "index.html")]);
        await Database.PersistAsync(app);
        var settings = SystemSettings.Create(60, 3600, 1, "UTC", chooseForSleep ? app.Views[0].Id : null, null).Value;
        await Database.PersistAsync(settings);
        return app;
    }

    private async Task<Result> DeleteAsync(App app)
    {
        await using var context = Database.CreateContext();
        return await new DeleteAppHandler(context, new NoOpPackageService()).HandleAsync(app.Id.Value, CancellationToken.None);
    }

    private async Task<IReadOnlyDictionary<AppId, int>> CountUsageAsync()
    {
        await using var context = Database.CreateContext();
        var apps = await context.Apps.Include(app => app.Views).AsNoTracking().ToListAsync();
        return await AppUsageQuery.CountPlacementsAsync(apps, context, CancellationToken.None);
    }

    private sealed class NoOpPackageService : IAppPackageService
    {
        public Task<AppStageResult> StageAsync(Stream package, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task DeleteAsync(string slug, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
