using System.Text.Json;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Application.Features.Apps;

public static class AppManifestTranslations
{
    public const string SettingsSection = "settings";
    public const string SecretsSection = "secrets";

    public static string Name(JsonElement manifest, string language) =>
        Translated(manifest, language, "name") ?? BaseString(manifest, "name") ?? string.Empty;

    public static IReadOnlyDictionary<string, string> ViewNames(JsonElement manifest, string language)
    {
        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        if (!manifest.TryGetProperty("views", out var views) || views.ValueKind != JsonValueKind.Array)
        {
            return names;
        }

        foreach (var view in views.EnumerateArray())
        {
            if (BaseString(view, "key") is { } key)
            {
                names[key] = TranslatedEntry(manifest, language, "views", key) ?? BaseString(view, "name") ?? key;
            }
        }

        return names;
    }

    public static string? FieldLabel(JsonElement manifest, string language, string section, string key, string? fallback) =>
        TranslatedEntry(manifest, language, section, key) ?? fallback;

    private static string? Translated(JsonElement manifest, string language, string property) =>
        LanguageBlock(manifest, language) is { } block ? BaseString(block, property) : null;

    private static string? TranslatedEntry(JsonElement manifest, string language, string section, string key)
    {
        if (LanguageBlock(manifest, language) is not { } block
            || !block.TryGetProperty(section, out var entries)
            || entries.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        return BaseString(entries, key);
    }

    private static JsonElement? LanguageBlock(JsonElement manifest, string language)
    {
        if (language == DisplayLanguages.Default
            || manifest.ValueKind != JsonValueKind.Object
            || !manifest.TryGetProperty("translations", out var translations)
            || translations.ValueKind != JsonValueKind.Object
            || !translations.TryGetProperty(language, out var block)
            || block.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        return block;
    }

    private static string? BaseString(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object
        && element.TryGetProperty(property, out var value)
        && value.ValueKind == JsonValueKind.String
        && !string.IsNullOrWhiteSpace(value.GetString())
            ? value.GetString()
            : null;
}
