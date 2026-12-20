namespace EinkTerminal.Application.Features.Rendering;

public enum SystemViewKind
{
    Pending,
    Sleeping,
    NothingScheduled,
    Error,
}

public sealed record SleepingScreen(TimeOnly From, TimeOnly Until, TimeOnly Now, bool Night, string? NextSlideName)
{
    private const int NightStartsAtHour = 22;
    private const int NightEndsAtHour = 6;

    public static SleepingScreen FromLocalTimes(
        DateTimeOffset localSleepFrom,
        DateTimeOffset localSleepUntil,
        DateTimeOffset localNow,
        string? nextSlideName)
    {
        var now = TruncateToMinute(localNow);
        return new SleepingScreen(
            TimeOnly.FromDateTime(localSleepFrom.DateTime),
            TimeOnly.FromDateTime(localSleepUntil.DateTime),
            TimeOnly.FromDateTime(now.DateTime),
            IsNight(localSleepUntil, now),
            string.IsNullOrWhiteSpace(nextSlideName) ? null : nextSlideName);
    }

    public static bool IsNight(DateTimeOffset localSleepUntil, DateTimeOffset localNow) =>
        localSleepUntil.Date > localNow.Date
        || localNow.Hour >= NightStartsAtHour
        || localNow.Hour < NightEndsAtHour;

    public static DateTimeOffset TruncateToMinute(DateTimeOffset moment) =>
        new(moment.Year, moment.Month, moment.Day, moment.Hour, moment.Minute, 0, moment.Offset);
}

public sealed record SystemView(SystemViewKind Kind, string Text, SleepingScreen? Sleeping = null, int AppCount = 0)
{
    public static SystemView Pending() => new(SystemViewKind.Pending, string.Empty);

    public static SystemView Asleep(SleepingScreen screen) => new(SystemViewKind.Sleeping, string.Empty, screen);

    public static SystemView NothingScheduled(int appCount) =>
        new(SystemViewKind.NothingScheduled, string.Empty, null, Math.Max(0, appCount));

    public static SystemView Error(string reason) => new(SystemViewKind.Error, reason);

    public string Slug => Kind switch
    {
        SystemViewKind.Pending => "pending",
        SystemViewKind.Sleeping => "sleeping",
        SystemViewKind.NothingScheduled => "empty",
        SystemViewKind.Error => "error",
        _ => "system",
    };

    public Uri Url(IInternalViewUrlBuilder urlBuilder, string language) => Kind switch
    {
        SystemViewKind.Pending => urlBuilder.ForSystemPending(language),
        SystemViewKind.Sleeping when Sleeping is not null => urlBuilder.ForSystemSleeping(Sleeping, language),
        SystemViewKind.NothingScheduled => urlBuilder.ForSystemNothingScheduled(AppCount, language),
        SystemViewKind.Error => urlBuilder.ForSystemError(Text, language),
        _ => urlBuilder.ForSystemNothingScheduled(AppCount, language),
    };
}
