namespace EinkTerminal.Domain.Devices;

public sealed record DeviceStatus(
    int? BatteryPercent,
    int? WifiRssi,
    string? FirmwareVersion,
    int? RefreshRateSeconds,
    DateTimeOffset? SleepUntil)
{
    public static DeviceStatus Unknown { get; } = new(null, null, null, null, null);

    public DeviceStatus Merge(DeviceStatus reported) => this with
    {
        BatteryPercent = reported.BatteryPercent ?? BatteryPercent,
        WifiRssi = reported.WifiRssi ?? WifiRssi,
        FirmwareVersion = reported.FirmwareVersion ?? FirmwareVersion,
        RefreshRateSeconds = reported.RefreshRateSeconds ?? RefreshRateSeconds,
        SleepUntil = reported.SleepUntil ?? SleepUntil,
    };
}
