namespace EinkTerminal.RenderWorker.Rendering;

public sealed class RenderWorkerOptions
{
    public const string SectionName = "RenderWorker";

    public int NavigationTimeoutMs { get; init; } = 15000;

    public bool BlockExternalRequests { get; init; } = true;
}
