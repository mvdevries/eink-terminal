using System.Text.Json;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Devices;

public sealed class DeviceLog : AggregateRoot<DeviceLogId>
{
    public const int MaxMessageLength = 2000;
    public const string DefaultLevel = "info";

    private static readonly HashSet<string> KnownLevels = ["debug", "info", "warn", "error"];

    private DeviceLog()
    {
    }

    public DeviceId DeviceId { get; private set; }

    public DateTimeOffset Timestamp { get; private set; }

    public string Level { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public JsonDocument? Payload { get; private set; }

    public static Result<DeviceLog> Record(
        DeviceId deviceId,
        DateTimeOffset timestamp,
        string? level,
        string? message,
        JsonDocument? payload)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Error.Invalid("device_log.message_required", "A log message is required.");
        }

        return new DeviceLog
        {
            Id = DeviceLogId.New(),
            DeviceId = deviceId,
            Timestamp = timestamp,
            Level = NormalizeLevel(level),
            Message = Truncate(message.Trim()),
            Payload = payload,
        };
    }

    public static string NormalizeLevel(string? level)
    {
        var candidate = level?.Trim().ToLowerInvariant() ?? string.Empty;
        return candidate switch
        {
            "warning" => "warn",
            "err" or "fatal" or "critical" => "error",
            _ => KnownLevels.Contains(candidate) ? candidate : DefaultLevel,
        };
    }

    private static string Truncate(string message) =>
        message.Length > MaxMessageLength ? message[..MaxMessageLength] : message;
}
