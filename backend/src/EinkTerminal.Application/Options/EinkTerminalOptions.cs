namespace EinkTerminal.Application.Options;

public sealed class EinkTerminalOptions
{
    public const string SectionName = "EinkTerminal";

    public string BaseUrl { get; set; } = "http://localhost:4304";

    public string PublicBaseUrl { get; set; } = string.Empty;

    public string DataRoot { get; set; } = "/data";

    public string TimeZone { get; set; } = string.Empty;

    public string EffectivePublicBaseUrl => string.IsNullOrWhiteSpace(PublicBaseUrl) ? BaseUrl : PublicBaseUrl;
}
