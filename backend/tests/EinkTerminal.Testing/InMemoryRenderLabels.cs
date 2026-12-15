using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Testing;

public sealed class InMemoryRenderLabels : IRenderLabels
{
    public Dictionary<ViewId, RenderViewLabel> Views { get; } = [];

    public Dictionary<SlideViewId, RenderPlacementLabel> Placements { get; } = [];

    public Task<IReadOnlyDictionary<ViewId, RenderViewLabel>> FindViewLabelsAsync(IReadOnlyCollection<ViewId> viewIds, CancellationToken cancellationToken)
    {
        IReadOnlyDictionary<ViewId, RenderViewLabel> found = Views
            .Where(pair => viewIds.Contains(pair.Key))
            .ToDictionary(pair => pair.Key, pair => pair.Value);
        return Task.FromResult(found);
    }

    public Task<RenderPlacementLabel?> FindPlacementAsync(SlideViewId slideViewId, CancellationToken cancellationToken) =>
        Task.FromResult(Placements.TryGetValue(slideViewId, out var placement) ? placement : null);
}
