using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Scheduling;

public sealed class ScheduleResolver(DatabaseContext context)
{
    public async Task<ScheduleResolution> ResolveForDeviceAsync(
        DeviceId deviceId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var settings = await ReadSettingsAsync(cancellationToken);

        var schedule = await context.Schedules
            .SingleOrDefaultAsync(value => value.DeviceId == deviceId, cancellationToken);
        if (schedule is null)
        {
            return ScheduleResolution.Idle(settings.MaxRefreshSeconds);
        }

        var plans = await context.DayPlans
            .Where(plan => plan.ScheduleId == schedule.Id)
            .ToListAsync(cancellationToken);
        var lookup = plans.ToDictionary(plan => plan.Id);

        return Scheduler.Resolve(schedule, lookup, now, settings);
    }

    private async Task<SchedulerSettings> ReadSettingsAsync(CancellationToken cancellationToken)
    {
        var settings = await context.SystemSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        if (settings is null || settings.RefreshMinSeconds <= 0 || settings.RefreshMaxSeconds < settings.RefreshMinSeconds)
        {
            return SchedulerSettings.Default;
        }

        return new SchedulerSettings(settings.RefreshMinSeconds, settings.RefreshMaxSeconds);
    }
}
