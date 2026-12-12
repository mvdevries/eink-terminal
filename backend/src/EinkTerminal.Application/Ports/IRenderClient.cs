namespace EinkTerminal.Application.Ports;

public sealed record RenderedImage(byte[] Png, int DurationMs);

public interface IRenderClient
{
    Task<RenderedImage> RenderAsync(Uri url, int width, int height, CancellationToken cancellationToken);
}
