using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Api.Contracts.Platform;

public static class SettingsMappings
{
    public static SettingsResponse ToResponse(this SystemSettings settings, string baseUrl, string timeZone) => new(
        settings.RefreshMinSeconds,
        settings.RefreshMaxSeconds,
        settings.RetentionHours,
        timeZone,
        settings.SleepScreenViewId?.Value,
        settings.NothingScheduledScreenViewId?.Value,
        baseUrl,
        settings.DisplayLanguage);

    public static SystemSettingsUpdate ToUpdate(this UpdateSettingsRequest request) => new(
        request.RefreshMinSeconds,
        request.RefreshMaxSeconds,
        request.RetentionHours,
        ToViewId(request.SleepScreenViewId),
        ToViewId(request.NothingScheduledScreenViewId),
        request.DisplayLanguage);

    private static ViewId? ToViewId(Guid? value) => value is { } id ? new ViewId(id) : null;
}
