namespace EinkTerminal.Domain.Devices;

public readonly record struct DeviceId(Guid Value)
{
    public static DeviceId New() => new(Guid.CreateVersion7());
}
