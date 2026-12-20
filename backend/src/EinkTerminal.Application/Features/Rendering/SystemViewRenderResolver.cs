using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Application.Features.Rendering;

public sealed class SystemViewRenderResolver(
    IRenderRepository repository,
    IRenderPipeline pipeline,
    IImageStore imageStore,
    IInternalViewUrlBuilder urlBuilder,
    IDisplayLanguageSource displayLanguage)
{
    private const int Width = SlideCompositionHtml.FullWidth;
    private const int Height = SlideCompositionHtml.FullHeight;
    private const int TemplateVersion = 3;

    public async Task<Result<Render>> ResolveAsync(SystemView view, CancellationToken cancellationToken)
    {
        var url = view.Url(urlBuilder, await displayLanguage.GetAsync(cancellationToken));
        var contentKey = SystemViewContentKey(url);
        var contentHash = ContentHash.Compute(contentKey);

        var cached = await ReusableRender.FindAsync(repository, imageStore, contentHash, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var target = new RenderTarget(url, contentKey, view.Slug, null, null, Width, Height);
        var render = await pipeline.RenderAsync(target, cancellationToken);
        return render.Status == RenderStatus.Ok
            ? render
            : RenderErrors.SystemViewUnavailable;
    }

    private static string SystemViewContentKey(Uri url) => $"{url}|{Width}x{Height}|v{TemplateVersion}|e{RenderEncoding.Version}";
}
