using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class EfRenderLabels(DatabaseContext context) : IRenderLabels
{
    public async Task<IReadOnlyDictionary<ViewId, RenderViewLabel>> FindViewLabelsAsync(IReadOnlyCollection<ViewId> viewIds, CancellationToken cancellationToken)
    {
        if (viewIds.Count == 0)
        {
            return new Dictionary<ViewId, RenderViewLabel>();
        }

        var ids = viewIds.ToList();
        var rows = await context.Apps.AsNoTracking()
            .SelectMany(app => app.Views
                .Where(view => ids.Contains(view.Id))
                .Select(view => new { view.Id, AppName = app.Name, ViewName = view.Name }))
            .ToListAsync(cancellationToken);
        return rows.ToDictionary(row => row.Id, row => new RenderViewLabel(row.AppName, row.ViewName));
    }

    public async Task<RenderPlacementLabel?> FindPlacementAsync(SlideViewId slideViewId, CancellationToken cancellationToken)
    {
        var placements = await context.DayPlans.AsNoTracking()
            .SelectMany(plan => plan.Blocks
                .Where(block => block.Slides.Any(slide => slide.Views.Any(view => view.Id == slideViewId)))
                .Select(block => new RenderPlacementLabel(plan.Name, block.Start, block.End)))
            .Take(1)
            .ToListAsync(cancellationToken);
        return placements.Count > 0 ? placements[0] : null;
    }
}
