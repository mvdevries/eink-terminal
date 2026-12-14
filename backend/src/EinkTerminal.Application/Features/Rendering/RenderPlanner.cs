using Microsoft.Extensions.Logging;

namespace EinkTerminal.Application.Features.Rendering;

public sealed class RenderPlanner(
    IRenderPlan plan,
    IRenderPipeline pipeline,
    IStateScreenPreRenderer stateScreens,
    ILogger<RenderPlanner> logger)
{
    public async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        var targets = await plan.GetCurrentAndNextAsync(cancellationToken);
        logger.LogDebug("Planner resolved {Count} render targets.", targets.Count);

        foreach (var target in targets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await pipeline.RenderAsync(target, cancellationToken);
        }

        await stateScreens.RenderForClaimedDevicesAsync(cancellationToken);
    }
}
