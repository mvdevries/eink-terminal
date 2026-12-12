namespace EinkTerminal.Domain.Devices;

public readonly record struct DeviceLogId(Guid Value)
{
    public static DeviceLogId New() => new(Guid.CreateVersion7());
}
