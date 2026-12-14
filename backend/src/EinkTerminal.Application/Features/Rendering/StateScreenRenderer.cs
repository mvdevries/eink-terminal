using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public sealed class StateScreenRenderer(
    IStandaloneViewSource viewSource,
    IInternalViewUrlBuilder urlBuilder,
    IRenderPipeline pipeline,
    StateScreenRenderRegistry registry)
{
    public async Task RenderAsync(
        DeviceId deviceId,
        ScheduleResolution resolution,
        StateScreenSettings settings,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var viewId = settings.ChosenViewFor(resolution.Outcome);
        var state = settings.DeviceStateFor(resolution, now);
        if (viewId is not { } chosen || state is null)
        {
            registry.Forget(deviceId);
            return;
        }

        var standalone = await viewSource.ResolveAsync(chosen, refreshData: true, cancellationToken);
        if (standalone is null)
        {
            registry.Forget(deviceId);
            return;
        }

        var target = ViewCompositionFactory.ToStateTarget(standalone.View, urlBuilder.ForStateView(chosen, state), standalone.Data, state);
        var render = await pipeline.RenderAsync(target, cancellationToken);
        if (render.Status == RenderStatus.Ok)
        {
            registry.Record(deviceId, new StateScreenRender(resolution.Outcome, chosen, render.Id));
        }
        else
        {
            registry.Forget(deviceId);
        }
    }
}
