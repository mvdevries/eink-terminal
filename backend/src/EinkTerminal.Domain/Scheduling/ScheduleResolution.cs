namespace EinkTerminal.Domain.Scheduling;

public enum ScheduleOutcome
{
    Slide,
    Sleeping,
    NothingScheduled,
}

public sealed record ScheduleResolution(
    ScheduleOutcome Outcome,
    int RefreshRateSeconds,
    BlockId? BlockId,
    Slide? Slide)
{
    public DateTimeOffset? SleepFrom { get; init; }

    public DateTimeOffset? SleepUntil { get; init; }

    public Slide? NextSlide { get; init; }

    public string? NextSlideName { get; init; }

    public static ScheduleResolution OnSlide(BlockId blockId, Slide slide, int refreshRateSeconds) =>
        new(ScheduleOutcome.Slide, refreshRateSeconds, blockId, slide);

    public static ScheduleResolution Sleeping(
        int refreshRateSeconds,
        DateTimeOffset sleepFrom,
        DateTimeOffset sleepUntil,
        Slide? nextSlide) =>
        new(ScheduleOutcome.Sleeping, refreshRateSeconds, null, null)
        {
            SleepFrom = sleepFrom,
            SleepUntil = sleepUntil,
            NextSlide = nextSlide,
        };

    public static ScheduleResolution NothingScheduled(int refreshRateSeconds) =>
        new(ScheduleOutcome.NothingScheduled, refreshRateSeconds, null, null);
}
