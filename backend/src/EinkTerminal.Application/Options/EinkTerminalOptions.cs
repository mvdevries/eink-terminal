namespace EinkTerminal.Application.Options;

public sealed class EinkTerminalOptions
{
    public const string SectionName = "EinkTerminal";

    public string BaseUrl { get; set; } = "http://localhost:5080";

    public string DataRoot { get; set; } = "/data";
}
