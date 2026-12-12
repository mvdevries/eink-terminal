namespace EinkTerminal.Api.Contracts.Platform;

public sealed record SettingsResponse(
    int RefreshMinSeconds,
    int RefreshMaxSeconds,
    int RetentionDays,
    string IdleMessage,
    string TimeZone,
    string BaseUrl);

public sealed record UpdateSettingsRequest(
    int RefreshMinSeconds,
    int RefreshMaxSeconds,
    int RetentionDays,
    string IdleMessage,
    string TimeZone);
