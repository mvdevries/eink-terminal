namespace EinkTerminal.Application.Features.Rendering;

public interface IRenderPlan
{
    Task<IReadOnlyList<RenderTarget>> GetCurrentAndNextAsync(CancellationToken cancellationToken);
}
