using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Platform;

public sealed class SystemSettings : AggregateRoot<SystemSettingsId>
{
    public const int DefaultRefreshMinSeconds = 60;
    public const int DefaultRefreshMaxSeconds = 3600;
    public const int DefaultRetentionHours = 1;
    public const int MinRetentionHours = 1;
    public const int MaxRetentionHours = 720;
    public const string DefaultTimeZone = "Europe/Amsterdam";

    private const int TimeZoneMaxLength = 64;

    private SystemSettings()
    {
    }

    public int RefreshMinSeconds { get; private set; }

    public int RefreshMaxSeconds { get; private set; }

    public int RetentionHours { get; private set; }

    public string TimeZone { get; private set; } = string.Empty;

    public ViewId? SleepScreenViewId { get; private set; }

    public ViewId? NothingScheduledScreenViewId { get; private set; }

    public static SystemSettings CreateDefault() =>
        Create(DefaultRefreshMinSeconds, DefaultRefreshMaxSeconds, DefaultRetentionHours, DefaultTimeZone).Value;

    public static Result<SystemSettings> Create(
        int refreshMinSeconds,
        int refreshMaxSeconds,
        int retentionHours,
        string timeZone,
        ViewId? sleepScreenViewId = null,
        ViewId? nothingScheduledScreenViewId = null)
    {
        var validation = Validate(refreshMinSeconds, refreshMaxSeconds, retentionHours, timeZone);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        return new SystemSettings
        {
            Id = SystemSettingsId.New(),
            RefreshMinSeconds = refreshMinSeconds,
            RefreshMaxSeconds = refreshMaxSeconds,
            RetentionHours = retentionHours,
            TimeZone = timeZone.Trim(),
            SleepScreenViewId = sleepScreenViewId,
            NothingScheduledScreenViewId = nothingScheduledScreenViewId,
        };
    }

    public Result Update(
        int refreshMinSeconds,
        int refreshMaxSeconds,
        int retentionHours,
        string timeZone,
        ViewId? sleepScreenViewId,
        ViewId? nothingScheduledScreenViewId)
    {
        var validation = Validate(refreshMinSeconds, refreshMaxSeconds, retentionHours, timeZone);
        if (validation.IsFailure)
        {
            return validation;
        }

        RefreshMinSeconds = refreshMinSeconds;
        RefreshMaxSeconds = refreshMaxSeconds;
        RetentionHours = retentionHours;
        TimeZone = timeZone.Trim();
        SleepScreenViewId = sleepScreenViewId;
        NothingScheduledScreenViewId = nothingScheduledScreenViewId;
        return Result.Success();
    }

    public bool UsesScreenView(ViewId viewId) =>
        SleepScreenViewId == viewId || NothingScheduledScreenViewId == viewId;

    public int ScreenViewUsageCount(ViewId viewId) =>
        (SleepScreenViewId == viewId ? 1 : 0) + (NothingScheduledScreenViewId == viewId ? 1 : 0);

    public bool ClearScreenViews(IReadOnlyCollection<ViewId> removedViewIds)
    {
        var changed = false;
        if (SleepScreenViewId is { } sleep && removedViewIds.Contains(sleep))
        {
            SleepScreenViewId = null;
            changed = true;
        }

        if (NothingScheduledScreenViewId is { } nothing && removedViewIds.Contains(nothing))
        {
            NothingScheduledScreenViewId = null;
            changed = true;
        }

        return changed;
    }

    private static Result Validate(int refreshMinSeconds, int refreshMaxSeconds, int retentionHours, string timeZone)
    {
        if (refreshMinSeconds <= 0)
        {
            return Error.Invalid("system_settings.refresh_min_invalid", "The minimum refresh must be greater than zero seconds.");
        }

        if (refreshMaxSeconds < refreshMinSeconds)
        {
            return Error.Invalid("system_settings.refresh_range_invalid", "The maximum refresh must be greater than or equal to the minimum refresh.");
        }

        if (retentionHours < MinRetentionHours || retentionHours > MaxRetentionHours)
        {
            return Error.Invalid("system_settings.retention_invalid", "The retention period must be between 1 and 720 hours.");
        }

        if (string.IsNullOrWhiteSpace(timeZone) || timeZone.Trim().Length > TimeZoneMaxLength)
        {
            return Error.Invalid("system_settings.time_zone_invalid", "The time zone must not be empty and must fit within the allowed length.");
        }

        return Result.Success();
    }
}
