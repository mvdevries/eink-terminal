using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Platform;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Scheduling;

public sealed class ScheduleResolver(DatabaseContext context, SlideSkipResolver skipResolver, ServerTimeZone serverTimeZone)
{
    public async Task<ScheduleResolution> ResolveForDeviceAsync(
        DeviceId deviceId,
        DateTimeOffset now,
        CancellationToken cancellationToken,
        bool refreshData = false)
    {
        var systemSettings = await context.SystemSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        var settings = SchedulerSettingsFrom(systemSettings);
        var localNow = serverTimeZone.ToLocal(now);

        var schedule = await context.Schedules
            .SingleOrDefaultAsync(value => value.DeviceId == deviceId, cancellationToken);
        if (schedule is null)
        {
            return ScheduleResolution.NothingScheduled(settings.MaxRefreshSeconds);
        }

        var plans = await context.DayPlans
            .Where(plan => plan.ScheduleId == schedule.Id)
            .ToListAsync(cancellationToken);
        var lookup = plans.ToDictionary(plan => plan.Id);
        var skipped = await skipResolver.FindSkippedAsync(plans, refreshData, cancellationToken);

        var resolution = Scheduler.Resolve(schedule, lookup, localNow, settings, skipped);
        return await WithNextSlideNameAsync(resolution, cancellationToken);
    }

    private async Task<ScheduleResolution> WithNextSlideNameAsync(ScheduleResolution resolution, CancellationToken cancellationToken)
    {
        var viewId = FirstViewIdOf(resolution.NextSlide);
        if (viewId is null)
        {
            return resolution;
        }

        var targetViewId = viewId.Value;
        var name = await context.Apps.AsNoTracking()
            .Where(app => app.Views.Any(view => view.Id == targetViewId))
            .Select(app => app.Name)
            .FirstOrDefaultAsync(cancellationToken);

        return string.IsNullOrWhiteSpace(name) ? resolution : resolution with { NextSlideName = name };
    }

    private static ViewId? FirstViewIdOf(Slide? slide) =>
        slide?.Views
            .OrderBy(view => view.Position)
            .Select(view => (ViewId?)view.ViewId)
            .FirstOrDefault();

    private static SchedulerSettings SchedulerSettingsFrom(SystemSettings? settings)
    {
        if (settings is null || settings.RefreshMinSeconds <= 0 || settings.RefreshMaxSeconds < settings.RefreshMinSeconds)
        {
            return SchedulerSettings.Default;
        }

        return new SchedulerSettings(settings.RefreshMinSeconds, settings.RefreshMaxSeconds);
    }
}
