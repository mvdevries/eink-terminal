namespace EinkTerminal.Application.Options;

public sealed class RenderWorkerOptions
{
    public const string SectionName = "RenderWorker";

    public string BaseUrl { get; set; } = "http://localhost:5090";
}
