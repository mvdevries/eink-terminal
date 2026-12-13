namespace EinkTerminal.DeviceSimulator.Device;

public enum WakeReason
{
    Timer,
    Button,
    PowerCycle,
    Manual,
}

public static class WakeReasonExtensions
{
    public const string TimerSource = "timer";
    public const string ButtonSource = "EXT1";
    public const string PowerCycleSource = "powercycle";

    public static string ToUpdateSource(this WakeReason reason) => reason switch
    {
        WakeReason.Button => ButtonSource,
        WakeReason.PowerCycle => PowerCycleSource,
        _ => TimerSource,
    };
}
