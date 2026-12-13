using EinkTerminal.RenderWorker.Contracts;
using EinkTerminal.RenderWorker.Imaging;

namespace EinkTerminal.RenderWorker.Rendering;

public sealed class RenderService
{
    private readonly IScreenshotRenderer screenshotRenderer;

    public RenderService(IScreenshotRenderer screenshotRenderer) => this.screenshotRenderer = screenshotRenderer;

    public async Task<EncodedImage> RenderAsync(RenderRequest request, CancellationToken cancellationToken)
    {
        var capture = await screenshotRenderer.CaptureAsync(request, cancellationToken);
        var grayscale = PngImageDecoder.Decode(capture.Screenshot);
        var mask = capture.DitherMaskScreenshot is { } isolated
            ? DitherMask.FromIsolatedCapture(PngImageDecoder.Decode(isolated))
            : null;
        return TwoBitImageEncoder.Encode(grayscale, mask, RenderContract.MaxImageBytes);
    }
}
