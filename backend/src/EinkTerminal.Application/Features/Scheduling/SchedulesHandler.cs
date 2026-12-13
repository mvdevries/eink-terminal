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

        var ownPlans = await context.DayPlans
            .Include(plan => plan.Blocks)
            .Where(plan => plan.ScheduleId == scheduleId)
            .ToDictionaryAsync(plan => plan.Id, cancellationToken);

        if (assignments.Any(assignment => !ownPlans.ContainsKey(assignment.DayPlanId)))
        {
            return SchedulingErrors.UnknownDayPlan();
        }

        if (DayPlanOverlap.HasConflict(assignments, ownPlans))
        {
            return SchedulingErrors.OverlappingDayPlans();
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
