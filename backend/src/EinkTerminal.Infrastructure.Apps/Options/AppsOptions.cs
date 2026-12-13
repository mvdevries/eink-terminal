namespace EinkTerminal.Infrastructure.Apps.Options;

public sealed class AppsOptions
{
    public const string SectionName = "Apps";

    public string Root { get; set; } = "/data/apps";

    public int MaxZipEntries { get; set; } = 500;

    public long MaxEntryBytes { get; set; } = 5 * 1024 * 1024;

    public long MaxTotalBytes { get; set; } = 25 * 1024 * 1024;

    public IReadOnlyList<string> AllowedFileExtensions { get; set; } =
    [
        ".html",
        ".htm",
        ".css",
        ".js",
        ".mjs",
        ".json",
        ".svg",
        ".png",
        ".jpg",
        ".jpeg",
        ".gif",
        ".webp",
        ".woff",
        ".woff2",
        ".ttf",
        ".otf",
        ".txt",
        ".map",
    ];

    public int DataScriptTimeoutSeconds { get; set; } = 30;

    public long DataScriptMaxOutputBytes { get; set; } = 256 * 1024;

    public int DataScriptMaxStatements { get; set; } = 50_000_000;

    public long DataScriptMemoryLimitBytes { get; set; } = 128 * 1024 * 1024;

    public int DataScriptMaxFetchResponseBytes { get; set; } = 1024 * 1024;

    public long DataScriptMaxRequestBodyBytes { get; set; } = 64 * 1024;

    public IReadOnlyList<string> AllowedDataHosts { get; set; } = [];
}
