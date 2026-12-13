using System.Text.Json.Serialization;

namespace EinkTerminal.DeviceSimulator.Server;

public sealed record SetupResponse(
    [property: JsonPropertyName("status")] int? Status,
    [property: JsonPropertyName("api_key")] string? ApiKey,
    [property: JsonPropertyName("friendly_id")] string? FriendlyId,
    [property: JsonPropertyName("image_url")] string? ImageUrl,
    [property: JsonPropertyName("message")] string? Message);

public sealed record DisplayResponse(
    [property: JsonPropertyName("status")] int? Status,
    [property: JsonPropertyName("image_url")] string? ImageUrl,
    [property: JsonPropertyName("filename")] string? Filename,
    [property: JsonPropertyName("refresh_rate")] int? RefreshRate,
    [property: JsonPropertyName("reset_firmware")] bool? ResetFirmware,
    [property: JsonPropertyName("update_firmware")] bool? UpdateFirmware,
    [property: JsonPropertyName("firmware_url")] string? FirmwareUrl,
    [property: JsonPropertyName("special_function")] string? SpecialFunction)
{
    public const int ShowImageStatus = 0;
    public const int NotRegisteredStatus = 202;
}

public sealed record LogPayload(
    [property: JsonPropertyName("logs")] IReadOnlyList<LogPayloadEntry> Logs);

public sealed record LogPayloadEntry(
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("level")] string Level,
    [property: JsonPropertyName("created_at")] long CreatedAt,
    [property: JsonPropertyName("battery_voltage")] double BatteryVoltage,
    [property: JsonPropertyName("wifi_signal")] int WifiSignal,
    [property: JsonPropertyName("firmware_version")] string FirmwareVersion,
    [property: JsonPropertyName("refresh_rate")] int RefreshRate,
    [property: JsonPropertyName("wake_reason")] string WakeReason,
    [property: JsonPropertyName("free_heap_size")] int FreeHeapSize);

public sealed record ServerReply<T>(int StatusCode, T? Body, string? Failure)
    where T : class
{
    public bool IsOk => StatusCode == ServerStatus.Ok && Body is not null;
}

public static class ServerStatus
{
    public const int NoResponse = 0;
    public const int Ok = 200;
    public const int NotFound = 404;
}

public sealed record ImageDownload(int StatusCode, byte[]? Content, string? ContentType, string? Failure)
{
    public bool IsOk => StatusCode == ServerStatus.Ok && Content is not null && Failure is null;
}
