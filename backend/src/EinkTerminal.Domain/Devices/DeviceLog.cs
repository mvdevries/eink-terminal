using System.Text.Json;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Devices;

public sealed class DeviceLog : AggregateRoot<DeviceLogId>
{
    private DeviceLog()
    {
    }

    public DeviceId DeviceId { get; private set; }

    public DateTimeOffset Timestamp { get; private set; }

    public string Level { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public JsonDocument? Payload { get; private set; }
}
