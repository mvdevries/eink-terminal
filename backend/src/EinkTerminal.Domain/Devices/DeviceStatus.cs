namespace EinkTerminal.Domain.Devices;

public sealed record DeviceStatus(
    int? BatteryPercent,
    int? WifiRssi,
    string? FirmwareVersion,
    int? RefreshRateSeconds,
    DateTimeOffset? SleepUntil)
{
    public static DeviceStatus Unknown { get; } = new(null, null, null, null, null);
}
