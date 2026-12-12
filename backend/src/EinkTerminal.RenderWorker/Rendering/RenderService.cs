using EinkTerminal.RenderWorker.Contracts;
using EinkTerminal.RenderWorker.Imaging;

namespace EinkTerminal.RenderWorker.Rendering;

public sealed class RenderService
{
    private readonly IScreenshotRenderer screenshotRenderer;

    public RenderService(IScreenshotRenderer screenshotRenderer) => this.screenshotRenderer = screenshotRenderer;

    public async Task<EncodedImage> RenderAsync(RenderRequest request, CancellationToken cancellationToken)
    {
        var screenshot = await screenshotRenderer.CaptureAsync(request, cancellationToken);
        var grayscale = PngImageDecoder.Decode(screenshot);
        return TwoBitImageEncoder.Encode(grayscale, RenderContract.MaxImageBytes);
    }
}
