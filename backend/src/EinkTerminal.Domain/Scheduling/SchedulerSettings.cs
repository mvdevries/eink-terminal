namespace EinkTerminal.Domain.Scheduling;

public sealed record SchedulerSettings(int MinRefreshSeconds, int MaxRefreshSeconds)
{
    public static readonly SchedulerSettings Default = new(60, 3600);

    public int Clamp(double seconds)
    {
        var rounded = (int)Math.Ceiling(seconds);
        if (rounded < MinRefreshSeconds)
        {
            return MinRefreshSeconds;
        }

        return rounded > MaxRefreshSeconds ? MaxRefreshSeconds : rounded;
    }
}
