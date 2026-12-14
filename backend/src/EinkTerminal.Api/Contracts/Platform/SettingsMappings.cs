using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Api.Contracts.Platform;

public static class SettingsMappings
{
    public static SettingsResponse ToResponse(this SystemSettings settings, string baseUrl) => new(
        settings.RefreshMinSeconds,
        settings.RefreshMaxSeconds,
        settings.RetentionHours,
        settings.TimeZone,
        settings.SleepScreenViewId?.Value,
        settings.NothingScheduledScreenViewId?.Value,
        baseUrl);

    public static SystemSettingsUpdate ToUpdate(this UpdateSettingsRequest request) => new(
        request.RefreshMinSeconds,
        request.RefreshMaxSeconds,
        request.RetentionHours,
        request.TimeZone,
        ToViewId(request.SleepScreenViewId),
        ToViewId(request.NothingScheduledScreenViewId));

    private static ViewId? ToViewId(Guid? value) => value is { } id ? new ViewId(id) : null;
}
