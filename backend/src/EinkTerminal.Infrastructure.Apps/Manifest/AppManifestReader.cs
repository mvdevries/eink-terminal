using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Infrastructure.Apps.Manifest;

public static class AppManifestReader
{
    public static Result<AppManifest> Read(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return AppErrors.ManifestUnreadable();
        }

        try
        {
            var manifest = JsonSerializer.Deserialize<AppManifest>(json, AppManifestJson.Options);

            return manifest is null
                ? AppErrors.ManifestUnreadable()
                : manifest;
        }
        catch (JsonException)
        {
            return AppErrors.ManifestUnreadable();
        }
    }
}
