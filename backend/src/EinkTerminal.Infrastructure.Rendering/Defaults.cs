using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class EmptyRenderPlan : IRenderPlan
{
    public Task<IReadOnlyList<RenderTarget>> GetCurrentAndNextAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<RenderTarget>>([]);
}

public sealed class EmptySlideComposer : ISlideComposer
{
    public Task<CompositionModel?> ComposeAsync(SlideId slideId, CancellationToken cancellationToken) =>
        Task.FromResult<CompositionModel?>(null);
}
