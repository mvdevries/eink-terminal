using EinkTerminal.RenderWorker.Contracts;

namespace EinkTerminal.RenderWorker.Rendering;

public interface IScreenshotRenderer
{
    Task<byte[]> CaptureAsync(RenderRequest request, CancellationToken cancellationToken);
}
