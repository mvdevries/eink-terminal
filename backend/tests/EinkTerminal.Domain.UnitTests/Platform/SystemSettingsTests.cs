using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Domain.UnitTests.Platform;

public sealed class SystemSettingsTests
{
    [Test]
    [DisplayName("given the defaults when creating then the documented values are used")]
    public async Task GivenTheDefaultsWhenCreatingThenTheDocumentedValuesAreUsed()
    {
        var settings = SystemSettings.CreateDefault();

        await Assert.That(settings.RefreshMinSeconds).IsEqualTo(60);
        await Assert.That(settings.RefreshMaxSeconds).IsEqualTo(3600);
        await Assert.That(settings.RetentionHours).IsEqualTo(1);
        await Assert.That(settings.SleepScreenViewId).IsNull();
        await Assert.That(settings.NothingScheduledScreenViewId).IsNull();
        await Assert.That(settings.Id.Value).IsNotEqualTo(Guid.Empty);
    }

    [Test]
    [DisplayName("given a maximum below the minimum when creating then it fails")]
    public async Task GivenAMaximumBelowTheMinimumWhenCreatingThenItFails()
    {
        var result = SystemSettings.Create(600, 300, 7);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.Invalid);
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.refresh_range_invalid");
    }

    [Test]
    [DisplayName("given a non positive minimum when creating then it fails")]
    public async Task GivenANonPositiveMinimumWhenCreatingThenItFails()
    {
        var result = SystemSettings.Create(0, 3600, 7);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.refresh_min_invalid");
    }

    [Test]
    [DisplayName("given a retention outside the hour bounds when creating then it fails")]
    [Arguments(0)]
    [Arguments(721)]
    public async Task GivenARetentionOutsideTheHourBoundsWhenCreatingThenItFails(int retentionHours)
    {
        var result = SystemSettings.Create(60, 3600, retentionHours);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.retention_invalid");
    }

    [Test]
    [DisplayName("given a retention on the hour bounds when creating then it succeeds")]
    [Arguments(1)]
    [Arguments(720)]
    public async Task GivenARetentionOnTheHourBoundsWhenCreatingThenItSucceeds(int retentionHours)
    {
        var result = SystemSettings.Create(60, 3600, retentionHours);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.RetentionHours).IsEqualTo(retentionHours);
    }

    [Test]
    [DisplayName("given valid values when updating then the fields are replaced")]
    public async Task GivenValidValuesWhenUpdatingThenTheFieldsAreReplaced()
    {
        var settings = SystemSettings.CreateDefault();
        var sleepView = ViewId.New();
        var nothingView = ViewId.New();

        var result = settings.Update(120, 1800, 14, sleepView, nothingView, DisplayLanguages.Dutch);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(settings.RefreshMinSeconds).IsEqualTo(120);
        await Assert.That(settings.RefreshMaxSeconds).IsEqualTo(1800);
        await Assert.That(settings.RetentionHours).IsEqualTo(14);
        await Assert.That(settings.SleepScreenViewId).IsEqualTo(sleepView);
        await Assert.That(settings.NothingScheduledScreenViewId).IsEqualTo(nothingView);
    }

    [Test]
    [DisplayName("given chosen views when updating to no views then both choices return to the default screen")]
    public async Task GivenChosenViewsWhenUpdatingToNoViewsThenBothChoicesReturnToTheDefaultScreen()
    {
        var settings = SystemSettings.Create(60, 3600, 1, ViewId.New(), ViewId.New()).Value;

        settings.Update(60, 3600, 1, null, null, DisplayLanguages.English);

        await Assert.That(settings.SleepScreenViewId).IsNull();
        await Assert.That(settings.NothingScheduledScreenViewId).IsNull();
    }

    [Test]
    [DisplayName("given an invalid update when updating then the existing values are kept")]
    public async Task GivenAnInvalidUpdateWhenUpdatingThenTheExistingValuesAreKept()
    {
        var settings = SystemSettings.CreateDefault();

        var result = settings.Update(0, 3600, 7, ViewId.New(), null, DisplayLanguages.English);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(settings.RefreshMinSeconds).IsEqualTo(60);
        await Assert.That(settings.SleepScreenViewId).IsNull();
    }

    [Test]
    [DisplayName("given a view chosen for both states when counting its usage then it counts twice")]
    public async Task GivenAViewChosenForBothStatesWhenCountingItsUsageThenItCountsTwice()
    {
        var view = ViewId.New();
        var settings = SystemSettings.Create(60, 3600, 1, view, view).Value;

        var count = settings.ScreenViewUsageCount(view);

        await Assert.That(count).IsEqualTo(2);
        await Assert.That(settings.UsesScreenView(view)).IsTrue();
        await Assert.That(settings.UsesScreenView(ViewId.New())).IsFalse();
    }

    [Test]
    [DisplayName("given a chosen view is removed when clearing then only that choice returns to the default")]
    public async Task GivenAChosenViewIsRemovedWhenClearingThenOnlyThatChoiceReturnsToTheDefault()
    {
        var removed = ViewId.New();
        var kept = ViewId.New();
        var settings = SystemSettings.Create(60, 3600, 1, removed, kept).Value;

        var changed = settings.ClearScreenViews([removed]);

        await Assert.That(changed).IsTrue();
        await Assert.That(settings.SleepScreenViewId).IsNull();
        await Assert.That(settings.NothingScheduledScreenViewId).IsEqualTo(kept);
    }

    [Test]
    [DisplayName("given no chosen view is removed when clearing then nothing changes")]
    public async Task GivenNoChosenViewIsRemovedWhenClearingThenNothingChanges()
    {
        var chosen = ViewId.New();
        var settings = SystemSettings.Create(60, 3600, 1, chosen, null).Value;

        var changed = settings.ClearScreenViews([ViewId.New()]);

        await Assert.That(changed).IsFalse();
        await Assert.That(settings.SleepScreenViewId).IsEqualTo(chosen);
    }

    [Test]
    [DisplayName("given the defaults when creating then the display language is english")]
    public async Task GivenTheDefaultsWhenCreatingThenTheDisplayLanguageIsEnglish()
    {
        var settings = SystemSettings.CreateDefault();

        await Assert.That(settings.DisplayLanguage).IsEqualTo(DisplayLanguages.English);
    }

    [Test]
    [DisplayName("given dutch when updating then the display language is dutch")]
    public async Task GivenDutchWhenUpdatingThenTheDisplayLanguageIsDutch()
    {
        var settings = SystemSettings.CreateDefault();

        var result = settings.Update(60, 3600, 1, null, null, DisplayLanguages.Dutch);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(settings.DisplayLanguage).IsEqualTo(DisplayLanguages.Dutch);
    }

    [Test]
    [DisplayName("given an unsupported language when updating then it fails and keeps the language")]
    public async Task GivenAnUnsupportedLanguageWhenUpdatingThenItFailsAndKeepsTheLanguage()
    {
        var settings = SystemSettings.CreateDefault();

        var result = settings.Update(60, 3600, 1, null, null, "de");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.display_language_invalid");
        await Assert.That(settings.DisplayLanguage).IsEqualTo(DisplayLanguages.English);
    }
}
