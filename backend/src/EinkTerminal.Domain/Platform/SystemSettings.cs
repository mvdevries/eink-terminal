using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Platform;

public sealed class SystemSettings : AggregateRoot<SystemSettingsId>
{
    public const int DefaultRefreshMinSeconds = 60;
    public const int DefaultRefreshMaxSeconds = 3600;
    public const int DefaultRetentionDays = 7;
    public const string DefaultIdleMessage = "No slide scheduled";
    public const string DefaultTimeZone = "Europe/Amsterdam";

    private const int IdleMessageMaxLength = 200;
    private const int TimeZoneMaxLength = 64;

    private SystemSettings()
    {
    }

    public int RefreshMinSeconds { get; private set; }

    public int RefreshMaxSeconds { get; private set; }

    public int RetentionDays { get; private set; }

    public string IdleMessage { get; private set; } = string.Empty;

    public string TimeZone { get; private set; } = string.Empty;

    public static SystemSettings CreateDefault() =>
        Create(DefaultRefreshMinSeconds, DefaultRefreshMaxSeconds, DefaultRetentionDays, DefaultIdleMessage, DefaultTimeZone).Value;

    public static Result<SystemSettings> Create(int refreshMinSeconds, int refreshMaxSeconds, int retentionDays, string idleMessage, string timeZone)
    {
        var validation = Validate(refreshMinSeconds, refreshMaxSeconds, retentionDays, idleMessage, timeZone);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        return new SystemSettings
        {
            Id = SystemSettingsId.New(),
            RefreshMinSeconds = refreshMinSeconds,
            RefreshMaxSeconds = refreshMaxSeconds,
            RetentionDays = retentionDays,
            IdleMessage = idleMessage.Trim(),
            TimeZone = timeZone.Trim(),
        };
    }

    public Result Update(int refreshMinSeconds, int refreshMaxSeconds, int retentionDays, string idleMessage, string timeZone)
    {
        var validation = Validate(refreshMinSeconds, refreshMaxSeconds, retentionDays, idleMessage, timeZone);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        RefreshMinSeconds = refreshMinSeconds;
        RefreshMaxSeconds = refreshMaxSeconds;
        RetentionDays = retentionDays;
        IdleMessage = idleMessage.Trim();
        TimeZone = timeZone.Trim();
        return Result.Success();
    }

    private static Result Validate(int refreshMinSeconds, int refreshMaxSeconds, int retentionDays, string idleMessage, string timeZone)
    {
        if (refreshMinSeconds <= 0)
        {
            return Error.Invalid("system_settings.refresh_min_invalid", "The minimum refresh must be greater than zero seconds.");
        }

        if (refreshMaxSeconds < refreshMinSeconds)
        {
            return Error.Invalid("system_settings.refresh_range_invalid", "The maximum refresh must be greater than or equal to the minimum refresh.");
        }

        if (retentionDays <= 0)
        {
            return Error.Invalid("system_settings.retention_invalid", "The retention period must be at least one day.");
        }

        if (string.IsNullOrWhiteSpace(idleMessage) || idleMessage.Trim().Length > IdleMessageMaxLength)
        {
            return Error.Invalid("system_settings.idle_message_invalid", "The idle message must not be empty and must fit within the allowed length.");
        }

        if (string.IsNullOrWhiteSpace(timeZone) || timeZone.Trim().Length > TimeZoneMaxLength)
        {
            return Error.Invalid("system_settings.time_zone_invalid", "The time zone must not be empty and must fit within the allowed length.");
        }

        return Result.Success();
    }
}
