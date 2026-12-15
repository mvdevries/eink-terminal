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


    private SystemSettings()
    {
    }

    public int RefreshMinSeconds { get; private set; }

    public int RefreshMaxSeconds { get; private set; }

    public int RetentionHours { get; private set; }

    public ViewId? SleepScreenViewId { get; private set; }

    public ViewId? NothingScheduledScreenViewId { get; private set; }

    public static SystemSettings CreateDefault() =>
        Create(DefaultRefreshMinSeconds, DefaultRefreshMaxSeconds, DefaultRetentionHours).Value;

    public static Result<SystemSettings> Create(
        int refreshMinSeconds,
        int refreshMaxSeconds,
        int retentionHours,
        ViewId? sleepScreenViewId = null,
        ViewId? nothingScheduledScreenViewId = null)
    {
        var validation = Validate(refreshMinSeconds, refreshMaxSeconds, retentionHours);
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
            SleepScreenViewId = sleepScreenViewId,
            NothingScheduledScreenViewId = nothingScheduledScreenViewId,
        };
    }

    public Result Update(
        int refreshMinSeconds,
        int refreshMaxSeconds,
        int retentionHours,
        ViewId? sleepScreenViewId,
        ViewId? nothingScheduledScreenViewId)
    {
        var validation = Validate(refreshMinSeconds, refreshMaxSeconds, retentionHours);
        if (validation.IsFailure)
        {
            return validation;
        }

        RefreshMinSeconds = refreshMinSeconds;
        RefreshMaxSeconds = refreshMaxSeconds;
        RetentionHours = retentionHours;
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

    private static Result Validate(int refreshMinSeconds, int refreshMaxSeconds, int retentionHours)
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

        return Result.Success();
    }
}
