using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Application.UnitTests.Support;

public sealed class ThrowingRenderClient : IRenderClient
{
    public int Calls { get; private set; }

    public Task<RenderedImage> RenderAsync(Uri url, int width, int height, CancellationToken cancellationToken)
    {
        Calls++;
        throw new InvalidOperationException("worker unavailable");
    }
}

public sealed class StubRenderPlan(IReadOnlyList<RenderTarget> targets) : IRenderPlan
{
    public Task<IReadOnlyList<RenderTarget>> GetCurrentAndNextAsync(CancellationToken cancellationToken) =>
        Task.FromResult(targets);
}

public sealed class RecordingRenderPipeline : IRenderPipeline
{
    public List<RenderTarget> Targets { get; } = [];

    public Task<Render> RenderAsync(RenderTarget target, CancellationToken cancellationToken)
    {
        Targets.Add(target);
        var render = Render.Succeeded(target.ViewId, target.SlideViewId, target.Width, target.Height, "image.png", "hash", "slide-hash-0001", 1, DateTimeOffset.UnixEpoch);
        return Task.FromResult(render);
    }
}

public static class Targets
{
    public static RenderTarget Slide(string contentKey) =>
        new(new Uri("http://localhost/internal/render/slides/1"), contentKey, "weather", null, null, 800, 480);
}
