using EinkTerminal.Application.Ports;

namespace EinkTerminal.Testing;

public sealed class FakeRenderClient : IRenderClient
{
    private static readonly byte[] OnePixelPng = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAAAAAA6fptVAAAACklEQVR4nGNgAAAAAgABSK+kcQAAAABJRU5ErkJggg==");

    public List<(Uri Url, int Width, int Height)> Calls { get; } = [];

    public bool Fails { get; set; }

    public Task<RenderedImage> RenderAsync(Uri url, int width, int height, CancellationToken cancellationToken)
    {
        Calls.Add((url, width, height));
        if (Fails)
        {
            throw new InvalidOperationException("render worker unavailable");
        }

        return Task.FromResult(new RenderedImage(OnePixelPng, 1));
    }
}
