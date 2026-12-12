using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Scheduling;

public sealed class SchedulesHandler(DatabaseContext context)
{
    public async Task<Result<Schedule>> GetByDeviceAsync(DeviceId deviceId, CancellationToken cancellationToken)
    {
        var schedule = await context.Schedules.SingleOrDefaultAsync(value => value.DeviceId == deviceId, cancellationToken);
        if (schedule is null)
        {
            return Error.NotFound("schedule.not_found", "The device has no schedule.");
        }

        return schedule;
    }

    public async Task<Result<Schedule>> SetDaysAsync(
        ScheduleId scheduleId,
        IReadOnlyList<ScheduleDayAssignment> assignments,
        CancellationToken cancellationToken)
    {
        var schedule = await context.Schedules.SingleOrDefaultAsync(value => value.Id == scheduleId, cancellationToken);
        if (schedule is null)
        {
            return Error.NotFound("schedule.not_found", "The schedule was not found.");
        }

        var ownPlanIds = await context.DayPlans
            .Where(plan => plan.ScheduleId == scheduleId)
            .Select(plan => plan.Id)
            .ToListAsync(cancellationToken);

        if (assignments.Any(assignment => !ownPlanIds.Contains(assignment.DayPlanId)))
        {
            return SchedulingErrors.UnknownDayPlan();
        }

        var result = schedule.SetDays(assignments);
        if (result.IsFailure)
        {
            return result.Error;
        }

        await context.SaveChangesAsync(cancellationToken);
        return schedule;
    }
}
