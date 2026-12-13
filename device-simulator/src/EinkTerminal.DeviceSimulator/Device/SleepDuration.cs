namespace EinkTerminal.DeviceSimulator.Device;

public static class SleepDuration
{
    public const double MinSpeedFactor = 1;
    public const double MaxSpeedFactor = 1000;
    public static readonly TimeSpan MinimumSleep = TimeSpan.FromSeconds(1);

    public static TimeSpan From(int refreshRateSeconds, double speedFactor)
    {
        var seconds = Math.Max(1, refreshRateSeconds) / Math.Clamp(speedFactor, MinSpeedFactor, MaxSpeedFactor);
        var duration = TimeSpan.FromSeconds(seconds);
        return duration < MinimumSleep ? MinimumSleep : duration;
    }
}
