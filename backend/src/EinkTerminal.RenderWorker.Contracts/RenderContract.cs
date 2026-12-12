namespace EinkTerminal.RenderWorker.Contracts;

public static class RenderContract
{
    public const string RenderPath = "/render";
    public const string DurationHeader = "X-Render-Duration-Ms";
    public const string ImageContentType = "image/png";
    public const int MaxImageBytes = 90_000;
}
