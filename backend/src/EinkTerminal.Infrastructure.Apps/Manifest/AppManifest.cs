using System.Text.Json;

namespace EinkTerminal.Infrastructure.Apps.Manifest;

public sealed record AppManifest
{
    public string? Slug { get; init; }

    public string? Name { get; init; }

    public string? Version { get; init; }

    public IReadOnlyList<ManifestView>? Views { get; init; }

    public IReadOnlyList<ManifestField>? Settings { get; init; }

    public IReadOnlyList<ManifestField>? Secrets { get; init; }

    public ManifestData? Data { get; init; }

    public IReadOnlyList<string>? Files { get; init; }

    public IReadOnlyDictionary<string, ManifestTranslation>? Translations { get; init; }
}

public sealed record ManifestTranslation
{
    public string? Name { get; init; }

    public IReadOnlyDictionary<string, string>? Views { get; init; }

    public IReadOnlyDictionary<string, string>? Settings { get; init; }

    public IReadOnlyDictionary<string, string>? Secrets { get; init; }
}

public sealed record ManifestView
{
    public string? Key { get; init; }

    public string? Name { get; init; }

    public string? Template { get; init; }

    public string? Entry { get; init; }

    public string? Preview { get; init; }
}

public sealed record ManifestField
{
    public string? Key { get; init; }

    public string? Label { get; init; }

    public string? Type { get; init; }

    public bool Required { get; init; }

    public JsonElement? Default { get; init; }

    public IReadOnlyList<string>? Options { get; init; }

    public double? Min { get; init; }

    public double? Max { get; init; }
}

public sealed record ManifestData
{
    public string? Entry { get; init; }

    public int? Ttl { get; init; }

    public IReadOnlyList<string>? AllowedHosts { get; init; }

    public IReadOnlyList<string>? AllowedHostSettings { get; init; }
}

internal static class AppManifestJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };
}
