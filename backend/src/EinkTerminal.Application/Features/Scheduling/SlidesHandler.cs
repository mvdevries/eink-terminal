using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Scheduling;

public sealed class SlidesHandler(DatabaseContext context)
{
    public async Task<Result<DayPlan>> AddAsync(
        DayPlanId dayPlanId,
        BlockId blockId,
        Layout layout,
        IReadOnlyList<SlideViewDefinition> views,
        CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        if (plan is null)
        {
            return SchedulingErrors.DayPlanNotFound();
        }

        var slide = plan.AddSlide(blockId, layout, views);
        if (slide.IsFailure)
        {
            return slide.Error;
        }

        await context.SaveChangesAsync(cancellationToken);
        return plan;
    }

    public async Task<Result<DayPlan>> UpdateAsync(
        DayPlanId dayPlanId,
        BlockId blockId,
        SlideId slideId,
        Layout layout,
        IReadOnlyList<SlideViewDefinition> views,
        CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        if (plan is null)
        {
            return SchedulingErrors.DayPlanNotFound();
        }

        var result = plan.UpdateSlide(blockId, slideId, layout, views);
        if (result.IsFailure)
        {
            return result.Error;
        }

        await context.SaveChangesAsync(cancellationToken);
        return plan;
    }

    public async Task<Result<DayPlan>> DeleteAsync(
        DayPlanId dayPlanId,
        BlockId blockId,
        SlideId slideId,
        CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        if (plan is null)
        {
            return SchedulingErrors.DayPlanNotFound();
        }

        var result = plan.RemoveSlide(blockId, slideId);
        if (result.IsFailure)
        {
            return result.Error;
        }

        await context.SaveChangesAsync(cancellationToken);
        return plan;
    }

    public async Task<Result<DayPlan>> ReorderAsync(
        DayPlanId dayPlanId,
        BlockId blockId,
        IReadOnlyList<SlideId> order,
        CancellationToken cancellationToken)
    {
        var plan = await FindAsync(dayPlanId, cancellationToken);
        if (plan is null)
        {
            return SchedulingErrors.DayPlanNotFound();
        }

        var result = plan.ReorderSlides(blockId, order);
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
