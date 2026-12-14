namespace EinkTerminal.Api.Contracts.Platform;

public sealed record SettingsResponse(
    int RefreshMinSeconds,
    int RefreshMaxSeconds,
    int RetentionHours,
    string TimeZone,
    Guid? SleepScreenViewId,
    Guid? NothingScheduledScreenViewId,
    string BaseUrl);

public sealed record UpdateSettingsRequest(
    int RefreshMinSeconds,
    int RefreshMaxSeconds,
    int RetentionHours,
    string TimeZone,
    Guid? SleepScreenViewId,
    Guid? NothingScheduledScreenViewId);
