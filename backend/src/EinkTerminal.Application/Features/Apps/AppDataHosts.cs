using System.Text.Json;

namespace EinkTerminal.Application.Features.Apps;

public static class AppDataHosts
{
    public static IReadOnlyList<string> Combine(
        IReadOnlyList<string> manifestHosts,
        IReadOnlyList<string> hostSettings,
        JsonDocument effectiveSettings)
    {
        var fromSettings = hostSettings
            .Select(key => SettingText(effectiveSettings.RootElement, key))
            .Select(HostFrom)
            .OfType<string>();

        return manifestHosts.Concat(fromSettings).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static string? HostFrom(string? value)
    {
        var text = value?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        var withScheme = text.Contains("://", StringComparison.Ordinal) ? text : "http://" + text;
        return Uri.TryCreate(withScheme, UriKind.Absolute, out var uri) && uri.Host.Length > 0 ? uri.Host : null;
    }

    private static string? SettingText(JsonElement settings, string key) =>
        settings.ValueKind == JsonValueKind.Object
        && settings.TryGetProperty(key, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
