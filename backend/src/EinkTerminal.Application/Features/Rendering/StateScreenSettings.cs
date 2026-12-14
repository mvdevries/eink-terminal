using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Platform;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record StateScreenSettings(
    ViewId? SleepScreenViewId,
    ViewId? NothingScheduledScreenViewId,
    string TimeZone,
    int AppCount)
{
    public static StateScreenSettings From(SystemSettings? settings, int appCount) => new(
        settings?.SleepScreenViewId,
        settings?.NothingScheduledScreenViewId,
        settings is null || string.IsNullOrWhiteSpace(settings.TimeZone) ? SystemSettings.DefaultTimeZone : settings.TimeZone,
        appCount);

    public bool HasChosenViews => SleepScreenViewId is not null || NothingScheduledScreenViewId is not null;

    public ViewId? ChosenViewFor(ScheduleOutcome outcome) => outcome switch
    {
        ScheduleOutcome.Sleeping => SleepScreenViewId,
        ScheduleOutcome.NothingScheduled => NothingScheduledScreenViewId,
        _ => null,
    };

    public DateTimeOffset ToLocal(DateTimeOffset moment) => SettingsTimeZone.ToLocal(moment, TimeZone);

    public DeviceScreenState? DeviceStateFor(ScheduleResolution resolution, DateTimeOffset now)
    {
        var state = resolution.Outcome switch
        {
            ScheduleOutcome.Sleeping => DeviceScreenState.SleepingState,
            ScheduleOutcome.NothingScheduled => DeviceScreenState.NothingScheduledState,
            _ => null,
        };
        if (state is null)
        {
            return null;
        }

        return new DeviceScreenState(
            state,
            SleepingScreen.TruncateToMinute(ToLocal(now)),
            LocalOrNull(resolution.SleepFrom),
            LocalOrNull(resolution.SleepUntil),
            resolution.NextSlideName,
            AppCount,
            TimeZone);
    }

    public SystemView BuiltInViewFor(ScheduleResolution resolution, DateTimeOffset now)
    {
        if (resolution is { Outcome: ScheduleOutcome.Sleeping, SleepFrom: { } from, SleepUntil: { } until })
        {
            return SystemView.Asleep(SleepingScreen.FromLocalTimes(ToLocal(from), ToLocal(until), ToLocal(now), resolution.NextSlideName));
        }

        return SystemView.NothingScheduled(AppCount);
    }

    private DateTimeOffset? LocalOrNull(DateTimeOffset? moment) => moment is { } value ? ToLocal(value) : null;
}
