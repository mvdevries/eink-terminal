using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Platform;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class StateScreenSettingsTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 12, 5, 42, TimeSpan.Zero);

    [Test]
    [DisplayName("given no stored settings when creating then the server time zone and no views are used")]
    public async Task GivenNoStoredSettingsWhenCreatingThenTheServerTimeZoneAndNoViewsAreUsed()
    {
        var settings = StateScreenSettings.From(null, 0, "Europe/Amsterdam");

        await Assert.That(settings.TimeZone).IsEqualTo("Europe/Amsterdam");
        await Assert.That(settings.HasChosenViews).IsFalse();
    }

    [Test]
    [DisplayName("given views per state when choosing then each state gets its own view")]
    public async Task GivenViewsPerStateWhenChoosingThenEachStateGetsItsOwnView()
    {
        var sleep = ViewId.New();
        var nothing = ViewId.New();
        var settings = new StateScreenSettings(sleep, nothing, "UTC", 1);

        await Assert.That(settings.ChosenViewFor(ScheduleOutcome.Sleeping)).IsEqualTo(sleep);
        await Assert.That(settings.ChosenViewFor(ScheduleOutcome.NothingScheduled)).IsEqualTo(nothing);
        await Assert.That(settings.ChosenViewFor(ScheduleOutcome.Slide)).IsNull();
    }

    [Test]
    [DisplayName("given a sleeping resolution when building the device state then times are local and now is truncated")]
    public async Task GivenASleepingResolutionWhenBuildingTheDeviceStateThenTimesAreLocalAndNowIsTruncated()
    {
        var settings = new StateScreenSettings(null, null, "Europe/Amsterdam", 3);
        var resolution = ScheduleResolution.Sleeping(3600, Now.AddHours(-1), Now.AddHours(2), null) with { NextSlideName = "Agenda" };

        var state = settings.DeviceStateFor(resolution, Now)!;

        await Assert.That(state.State).IsEqualTo("sleeping");
        await Assert.That(state.Now).IsEqualTo(new DateTimeOffset(2026, 12, 14, 13, 5, 0, TimeSpan.FromHours(1)));
        await Assert.That(state.Now.Offset).IsEqualTo(TimeSpan.FromHours(1));
        await Assert.That(state.SleepUntil!.Value.Hour).IsEqualTo(15);
        await Assert.That(state.NextSlideName).IsEqualTo("Agenda");
        await Assert.That(state.AppCount).IsEqualTo(3);
        await Assert.That(state.TimeZone).IsEqualTo("Europe/Amsterdam");
    }

    [Test]
    [DisplayName("given nothing scheduled when building the device state then no sleep window is set")]
    public async Task GivenNothingScheduledWhenBuildingTheDeviceStateThenNoSleepWindowIsSet()
    {
        var settings = new StateScreenSettings(null, null, "UTC", 0);

        var state = settings.DeviceStateFor(ScheduleResolution.NothingScheduled(3600), Now)!;

        await Assert.That(state.State).IsEqualTo("nothingScheduled");
        await Assert.That(state.SleepFrom).IsNull();
        await Assert.That(state.SleepUntil).IsNull();
    }

    [Test]
    [DisplayName("given an active slide when building the device state then there is none")]
    public async Task GivenAnActiveSlideWhenBuildingTheDeviceStateThenThereIsNone()
    {
        var settings = new StateScreenSettings(null, null, "UTC", 0);
        var plan = Support.SlidePlan.WithSlides(1);
        var resolution = ScheduleResolution.OnSlide(Support.SlidePlan.BlockId(plan), Support.SlidePlan.Slide(plan, 0), 60);

        var state = settings.DeviceStateFor(resolution, Now);

        await Assert.That(state).IsNull();
    }

    [Test]
    [DisplayName("given a sleeping resolution when choosing the built in view then it is the sleeping screen in local time")]
    public async Task GivenASleepingResolutionWhenChoosingTheBuiltInViewThenItIsTheSleepingScreenInLocalTime()
    {
        var settings = new StateScreenSettings(null, null, "Europe/Amsterdam", 3);
        var resolution = ScheduleResolution.Sleeping(3600, Now.AddHours(-1), Now.AddHours(2), null) with { NextSlideName = "Agenda" };

        var view = settings.BuiltInViewFor(resolution, Now);

        await Assert.That(view.Kind).IsEqualTo(SystemViewKind.Sleeping);
        await Assert.That(view.Sleeping!.From).IsEqualTo(new TimeOnly(12, 5, 42));
        await Assert.That(view.Sleeping.Until).IsEqualTo(new TimeOnly(15, 5, 42));
        await Assert.That(view.Sleeping.Now).IsEqualTo(new TimeOnly(13, 5));
        await Assert.That(view.Sleeping.NextSlideName).IsEqualTo("Agenda");
    }

    [Test]
    [DisplayName("given nothing scheduled when choosing the built in view then it carries the app count")]
    public async Task GivenNothingScheduledWhenChoosingTheBuiltInViewThenItCarriesTheAppCount()
    {
        var settings = new StateScreenSettings(null, null, "UTC", 4);

        var view = settings.BuiltInViewFor(ScheduleResolution.NothingScheduled(3600), Now);

        await Assert.That(view.Kind).IsEqualTo(SystemViewKind.NothingScheduled);
        await Assert.That(view.AppCount).IsEqualTo(4);
    }
}
