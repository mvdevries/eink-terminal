using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record RenderViewLabel(string AppName, string ViewName);

public sealed record RenderPlacementLabel(string DayPlanName, TimeOnly Start, TimeOnly End);

public interface IRenderLabels
{
    Task<IReadOnlyDictionary<ViewId, RenderViewLabel>> FindViewLabelsAsync(IReadOnlyCollection<ViewId> viewIds, CancellationToken cancellationToken);

    Task<RenderPlacementLabel?> FindPlacementAsync(SlideViewId slideViewId, CancellationToken cancellationToken);
}
