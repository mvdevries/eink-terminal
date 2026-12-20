using System.Text.Json;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Application.Features.Apps;

public static class AppManifestSchema
{
    public static IReadOnlyList<AppFieldModel> ReadSettings(JsonElement manifest, string language = DisplayLanguages.Default) =>
        ReadFields(manifest, AppManifestTranslations.SettingsSection, language);

    public static IReadOnlyList<AppFieldModel> ReadSecrets(JsonElement manifest, string language = DisplayLanguages.Default) =>
        ReadFields(manifest, AppManifestTranslations.SecretsSection, language);

    public static IReadOnlyList<string> ReadFiles(JsonElement manifest)
    {
        if (!manifest.TryGetProperty("files", out var files) || files.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var result = new List<string>(files.GetArrayLength());

        foreach (var file in files.EnumerateArray())
        {
            if (file.ValueKind == JsonValueKind.String)
            {
                result.Add(file.GetString()!);
            }
        }

        return result;
    }

    public static int? ReadDataTtl(JsonElement manifest)
    {
        if (manifest.TryGetProperty("data", out var data)
            && data.ValueKind == JsonValueKind.Object
            && data.TryGetProperty("ttl", out var ttl)
            && ttl.TryGetInt32(out var seconds))
        {
            return seconds;
        }

        return null;
    }

    public static IReadOnlyList<string> ReadDataAllowedHosts(JsonElement manifest)
    {
        if (!manifest.TryGetProperty("data", out var data)
            || data.ValueKind != JsonValueKind.Object
            || !data.TryGetProperty("allowedHosts", out var hosts)
            || hosts.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var result = new List<string>(hosts.GetArrayLength());

        foreach (var host in hosts.EnumerateArray())
        {
            if (host.ValueKind == JsonValueKind.String)
            {
                result.Add(host.GetString()!);
            }
        }

        return result;
    }

    public static IReadOnlyList<string> ReadDataAllowedHostSettings(JsonElement manifest)
    {
        if (!manifest.TryGetProperty("data", out var data)
            || data.ValueKind != JsonValueKind.Object
            || !data.TryGetProperty("allowedHostSettings", out var keys)
            || keys.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return keys.EnumerateArray()
            .Where(key => key.ValueKind == JsonValueKind.String)
            .Select(key => key.GetString()!)
            .ToList();
    }

    public static string? ReadViewPreview(JsonElement manifest, string viewKey)
    {
        if (!manifest.TryGetProperty("views", out var views) || views.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        return views.EnumerateArray()
            .Where(view => view.ValueKind == JsonValueKind.Object && HasKey(view, viewKey))
            .Select(PreviewOf)
            .FirstOrDefault(preview => preview is not null);
    }

    private static bool HasKey(JsonElement view, string viewKey) =>
        view.TryGetProperty("key", out var key)
        && key.ValueKind == JsonValueKind.String
        && string.Equals(key.GetString(), viewKey, StringComparison.Ordinal);

    private static string? PreviewOf(JsonElement view) =>
        view.TryGetProperty("preview", out var preview) && preview.ValueKind == JsonValueKind.String
            ? preview.GetString()
            : null;

    public static string? ReadDataEntry(JsonElement manifest)
    {
        if (manifest.TryGetProperty("data", out var data)
            && data.ValueKind == JsonValueKind.Object
            && data.TryGetProperty("entry", out var entry)
            && entry.ValueKind == JsonValueKind.String)
        {
            return entry.GetString();
        }

        return null;
    }

    private static IReadOnlyList<AppFieldModel> ReadFields(JsonElement manifest, string property, string language)
    {
        if (!manifest.TryGetProperty(property, out var fields) || fields.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var result = new List<AppFieldModel>(fields.GetArrayLength());

        foreach (var field in fields.EnumerateArray())
        {
            result.Add(Translate(ReadField(field), manifest, property, language));
        }

        return result;
    }

    private static AppFieldModel Translate(AppFieldModel field, JsonElement manifest, string section, string language) =>
        field with { Label = AppManifestTranslations.FieldLabel(manifest, language, section, field.Key, field.Label) };

    private static AppFieldModel ReadField(JsonElement field)
    {
        return new AppFieldModel(
            GetString(field, "key") ?? string.Empty,
            GetString(field, "label"),
            GetString(field, "type") ?? "string",
            field.TryGetProperty("required", out var required) && required.ValueKind == JsonValueKind.True,
            field.TryGetProperty("default", out var def) ? def.Clone() : null,
            ReadOptions(field),
            GetDouble(field, "min"),
            GetDouble(field, "max"));
    }

    private static IReadOnlyList<string>? ReadOptions(JsonElement field)
    {
        if (!field.TryGetProperty("options", out var options) || options.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        var result = new List<string>(options.GetArrayLength());

        foreach (var option in options.EnumerateArray())
        {
            if (option.ValueKind == JsonValueKind.String)
            {
                result.Add(option.GetString()!);
            }
        }

        return result;
    }

    private static string? GetString(JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static double? GetDouble(JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : null;
}
