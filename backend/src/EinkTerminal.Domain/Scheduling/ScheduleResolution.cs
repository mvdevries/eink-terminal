namespace EinkTerminal.Domain.Scheduling;

public enum ScheduleOutcome
{
    Slide,
    Idle,
}

public sealed record ScheduleResolution(
    ScheduleOutcome Outcome,
    int RefreshRateSeconds,
    BlockId? BlockId,
    Slide? Slide)
{
    public static ScheduleResolution Idle(int refreshRateSeconds) =>
        new(ScheduleOutcome.Idle, refreshRateSeconds, null, null);

    public static ScheduleResolution OnSlide(BlockId blockId, Slide slide, int refreshRateSeconds) =>
        new(ScheduleOutcome.Slide, refreshRateSeconds, blockId, slide);
}
