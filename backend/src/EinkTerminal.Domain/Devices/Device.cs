using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Domain.Devices;

public sealed class Device : AggregateRoot<DeviceId>
{
    private Device()
    {
    }

    public string MacAddress { get; private set; } = string.Empty;

    public string? Name { get; private set; }

    public string Model { get; private set; } = string.Empty;

    public ScheduleId? ScheduleId { get; private set; }

    public DeviceStatus Status { get; private set; } = DeviceStatus.Unknown;

    public Pairing Pairing { get; private set; } = null!;

    public DateTimeOffset? LastSeenAt { get; private set; }
}
