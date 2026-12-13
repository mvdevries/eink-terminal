using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Api.Contracts.Platform;

public static class SettingsMappings
{
    public static SettingsResponse ToResponse(this SystemSettings settings, string baseUrl) => new(
        settings.RefreshMinSeconds,
        settings.RefreshMaxSeconds,
        settings.RetentionDays,
        settings.IdleMessage,
        settings.TimeZone,
        baseUrl);
}
