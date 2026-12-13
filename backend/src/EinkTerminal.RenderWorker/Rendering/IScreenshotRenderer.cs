using EinkTerminal.RenderWorker.Contracts;

namespace EinkTerminal.RenderWorker.Rendering;

public interface IScreenshotRenderer
{
    Task<ScreenCapture> CaptureAsync(RenderRequest request, CancellationToken cancellationToken);
}
