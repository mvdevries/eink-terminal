using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Scheduling;

public sealed class BlocksHandler(DatabaseContext context)
{
    public async Task<Result<DayPlan>> AddAsync(
        DayPlanId dayPlanId,
        TimeOnly start,
        TimeOnly end,
        int intervalSeconds,
        Rotation rotation,
        CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        if (plan is null)
        {
            return SchedulingErrors.DayPlanNotFound();
        }

        var block = plan.AddBlock(start, end, intervalSeconds, rotation);
        if (block.IsFailure)
        {
            return block.Error;
        }

        if (await OverlapsOtherDayPlansAsync(plan, cancellationToken))
        {
            return SchedulingErrors.BlockOverlapsOtherDayPlan();
        }

        await context.SaveChangesAsync(cancellationToken);
        return plan;
    }

    public async Task<Result<DayPlan>> UpdateAsync(
        DayPlanId dayPlanId,
        BlockId blockId,
        TimeOnly start,
        TimeOnly end,
        int intervalSeconds,
        Rotation rotation,
        CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        if (plan is null)
        {
            return SchedulingErrors.DayPlanNotFound();
        }

        var result = plan.UpdateBlock(blockId, start, end, intervalSeconds, rotation);
        if (result.IsFailure)
        {
            return result.Error;
        }

        if (await OverlapsOtherDayPlansAsync(plan, cancellationToken))
        {
            return SchedulingErrors.BlockOverlapsOtherDayPlan();
        }

        await context.SaveChangesAsync(cancellationToken);
        return plan;
    }

    public async Task<Result<DayPlan>> DeleteAsync(DayPlanId dayPlanId, BlockId blockId, CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        if (plan is null)
        {
            return SchedulingErrors.DayPlanNotFound();
        }

        var result = plan.RemoveBlock(blockId);
        if (result.IsFailure)
        {
            return result.Error;
        }

        await context.SaveChangesAsync(cancellationToken);
        return plan;
    }

    private async Task<bool> OverlapsOtherDayPlansAsync(DayPlan plan, CancellationToken cancellationToken)
    {
        var schedule = await context.Schedules
            .AsNoTracking()
            .SingleOrDefaultAsync(value => value.Id == plan.ScheduleId, cancellationToken);
        if (schedule is null)
        {
            return false;
        }

        var otherIds = schedule.WeekdaysOf(plan.Id)
            .SelectMany(schedule.DayPlansFor)
            .Where(id => id != plan.Id)
            .Distinct()
            .ToList();
        if (otherIds.Count == 0)
        {
            return false;
        }

        var others = await context.DayPlans
            .AsNoTracking()
            .Where(other => otherIds.Contains(other.Id))
            .ToListAsync(cancellationToken);
        return others.Any(other => DayPlanOverlap.Overlap(plan, other));
    }

    private async Task<DayPlan?> FindAsync(DayPlanId dayPlanId, CancellationToken cancellationToken) =>
        await context.DayPlans.SingleOrDefaultAsync(plan => plan.Id == dayPlanId, cancellationToken);
}
