using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Application.Features.Platform;

public static class SettingsTimeZone
{
    public static TimeZoneInfo Find(string? timeZoneId)
    {
        if (TryFind(timeZoneId, out var zone) || TryFind(SystemSettings.DefaultTimeZone, out zone))
        {
            return zone;
        }

        return TimeZoneInfo.Utc;
    }

    public static DateTimeOffset ToLocal(DateTimeOffset moment, string? timeZoneId) =>
        TimeZoneInfo.ConvertTime(moment, Find(timeZoneId));

    private static bool TryFind(string? timeZoneId, out TimeZoneInfo zone)
    {
        zone = TimeZoneInfo.Utc;
        if (string.IsNullOrWhiteSpace(timeZoneId)
            || !TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId.Trim(), out var found))
        {
            return false;
        }

        zone = found;
        return true;
    }
}
