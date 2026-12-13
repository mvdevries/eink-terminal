using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Application.Features.Rendering;

public sealed class ViewRenderResolver(
    IStandaloneViewSource viewSource,
    IRenderRepository repository,
    IRenderPipeline pipeline,
    IImageStore imageStore,
    IInternalViewUrlBuilder urlBuilder)
{
    public async Task<Result<Render>> ResolveAsync(ViewId viewId, CancellationToken cancellationToken)
    {
        var standalone = await viewSource.ResolveAsync(viewId, refreshData: false, cancellationToken);
        if (standalone is null)
        {
            return RenderErrors.ViewNotFound;
        }

        var target = ViewCompositionFactory.ToTarget(standalone.View, urlBuilder.ForView(viewId), standalone.Data);
        var cached = await ReusableRender.FindAsync(repository, imageStore, ContentHash.Compute(target.ContentKey), cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var render = await pipeline.RenderAsync(target, cancellationToken);
        return render.Status == RenderStatus.Ok ? render : RenderErrors.ViewUnavailable;
    }
}
