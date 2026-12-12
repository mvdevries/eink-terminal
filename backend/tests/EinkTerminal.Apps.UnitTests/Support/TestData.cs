using EinkTerminal.Infrastructure.Apps.Manifest;
using EinkTerminal.Infrastructure.Apps.Options;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Apps.UnitTests.Support;

public static class TestData
{
    public static IOptions<AppsOptions> Options(AppsOptions? options = null) =>
        Microsoft.Extensions.Options.Options.Create(options ?? new AppsOptions());

    public static AppManifest ValidManifest() => new()
    {
        Slug = "weather",
        Name = "Weather",
        Version = "1.0.0",
        Views =
        [
            new ManifestView { Key = "full", Name = "Full", Template = "full", Entry = "views/full.html" },
        ],
        Settings =
        [
            new ManifestField { Key = "location", Label = "Location", Type = "string", Required = true },
        ],
        Secrets =
        [
            new ManifestField { Key = "apiKey", Label = "API key" },
        ],
        Data = new ManifestData { Entry = "data.js", Ttl = 600 },
        Files = ["views/full.html", "assets/style.css", "data.js"],
    };
}
