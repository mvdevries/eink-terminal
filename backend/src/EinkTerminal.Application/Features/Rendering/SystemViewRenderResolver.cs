using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Application.Features.Rendering;

public sealed class SystemViewRenderResolver(
    IRenderRepository repository,
    IRenderPipeline pipeline,
    IImageStore imageStore,
    IInternalViewUrlBuilder urlBuilder)
{
    private const int Width = SlideCompositionHtml.FullWidth;
    private const int Height = SlideCompositionHtml.FullHeight;

    public async Task<Result<string>> ResolveFilenameAsync(SystemView view, CancellationToken cancellationToken)
    {
        var url = view.Url(urlBuilder);
        var contentKey = SystemViewContentKey(url);
        var contentHash = ContentHash.Compute(contentKey);

        var cached = await FindCachedAsync(contentHash, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var target = new RenderTarget(url, contentKey, view.Slug, null, null, Width, Height);
        var render = await pipeline.RenderAsync(target, cancellationToken);
        return render.Status == RenderStatus.Ok
            ? render.Filename
            : RenderErrors.SystemViewUnavailable;
    }

    private async Task<string?> FindCachedAsync(string contentHash, CancellationToken cancellationToken)
    {
        var existing = await repository.FindFirstOkByContentHashAsync(contentHash, cancellationToken);
        if (existing?.ImagePath is not { } imagePath)
        {
            return null;
        }

        var stream = await imageStore.OpenReadAsync(imagePath, cancellationToken);
        if (stream is null)
        {
            return null;
        }

        await stream.DisposeAsync();
        return existing.Filename;
    }

    private static string SystemViewContentKey(Uri url) => $"{url}|{Width}x{Height}";
}
