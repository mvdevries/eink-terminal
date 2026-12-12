using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Scheduling;

public sealed class DayPlansHandler(DatabaseContext context)
{
    public async Task<Result<IReadOnlyList<DayPlanSummary>>> ListAsync(ScheduleId scheduleId, CancellationToken cancellationToken)
    {
        var scheduleExists = await context.Schedules.AnyAsync(schedule => schedule.Id == scheduleId, cancellationToken);
        if (!scheduleExists)
        {
            return Error.NotFound("schedule.not_found", "The schedule was not found.");
        }

        var plans = await context.DayPlans
            .Where(plan => plan.ScheduleId == scheduleId)
            .ToListAsync(cancellationToken);

        var schedule = await context.Schedules.SingleAsync(value => value.Id == scheduleId, cancellationToken);
        var usage = schedule.Days
            .GroupBy(day => day.DayPlanId)
            .ToDictionary(group => group.Key, group => group.Select(day => day.Weekday).OrderBy(weekday => weekday).ToList());

        IReadOnlyList<DayPlanSummary> summaries = plans
            .OrderBy(plan => plan.Name)
            .Select(plan => new DayPlanSummary(
                plan.Id,
                plan.Name,
                usage.TryGetValue(plan.Id, out var weekdays) ? weekdays : []))
            .ToList();

        return Result<IReadOnlyList<DayPlanSummary>>.Success(summaries);
    }

    public async Task<Result<DayPlan>> CreateAsync(ScheduleId scheduleId, string name, CancellationToken cancellationToken)
    {
        var scheduleExists = await context.Schedules.AnyAsync(schedule => schedule.Id == scheduleId, cancellationToken);
        if (!scheduleExists)
        {
            return Error.NotFound("schedule.not_found", "The schedule was not found.");
        }

        var plan = DayPlan.Create(scheduleId, name);
        if (plan.IsFailure)
        {
            return plan.Error;
        }

        context.DayPlans.Add(plan.Value);
        await context.SaveChangesAsync(cancellationToken);
        return plan;
    }

    public async Task<Result<DayPlan>> GetAsync(DayPlanId dayPlanId, CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        return plan is null ? SchedulingErrors.DayPlanNotFound() : plan;
    }

    public async Task<Result<DayPlan>> RenameAsync(DayPlanId dayPlanId, string name, CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        if (plan is null)
        {
            return SchedulingErrors.DayPlanNotFound();
        }

        var result = plan.Rename(name);
        if (result.IsFailure)
        {
            return result.Error;
        }

        await context.SaveChangesAsync(cancellationToken);
        return plan;
    }

    public async Task<Result> DeleteAsync(DayPlanId dayPlanId, CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        if (plan is null)
        {
            return SchedulingErrors.DayPlanNotFound();
        }

        var inUse = await context.Schedules.AnyAsync(
            schedule => schedule.Days.Any(day => day.DayPlanId == dayPlanId),
            cancellationToken);
        if (inUse)
        {
            return SchedulingErrors.DayPlanInUse();
        }

        context.DayPlans.Remove(plan);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private async Task<DayPlan?> FindAsync(DayPlanId dayPlanId, CancellationToken cancellationToken) =>
        await context.DayPlans.SingleOrDefaultAsync(plan => plan.Id == dayPlanId, cancellationToken);
}
