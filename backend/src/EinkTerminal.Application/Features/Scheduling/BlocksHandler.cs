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

    private async Task<DayPlan?> FindAsync(DayPlanId dayPlanId, CancellationToken cancellationToken) =>
        await context.DayPlans.SingleOrDefaultAsync(plan => plan.Id == dayPlanId, cancellationToken);
}
