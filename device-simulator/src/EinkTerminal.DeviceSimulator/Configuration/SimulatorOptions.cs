namespace EinkTerminal.DeviceSimulator.Configuration;

public sealed class SimulatorOptions
{
    public const string SectionName = "Simulator";
    public const string DefaultDataDirectory = "../../.data";
    public static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(20);

    public string DataDirectory { get; set; } = DefaultDataDirectory;

    public string? ServerUrl { get; set; }

    public string? MacAddress { get; set; }
}
