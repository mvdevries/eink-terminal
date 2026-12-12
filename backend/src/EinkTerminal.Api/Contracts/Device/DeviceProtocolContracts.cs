using System.Text.Json.Serialization;

namespace EinkTerminal.Api.Contracts.Device;

public sealed record SetupResponse(
    [property: JsonPropertyName("status")] int Status,
    [property: JsonPropertyName("api_key")] string ApiKey,
    [property: JsonPropertyName("friendly_id")] string FriendlyId,
    [property: JsonPropertyName("image_url")] string ImageUrl,
    [property: JsonPropertyName("message")] string Message);

public sealed record DisplayResponse(
    [property: JsonPropertyName("status")] int Status,
    [property: JsonPropertyName("image_url")] string ImageUrl,
    [property: JsonPropertyName("filename")] string Filename,
    [property: JsonPropertyName("refresh_rate")] int RefreshRate,
    [property: JsonPropertyName("reset_firmware")] bool ResetFirmware,
    [property: JsonPropertyName("update_firmware")] bool UpdateFirmware,
    [property: JsonPropertyName("firmware_url")] string? FirmwareUrl,
    [property: JsonPropertyName("special_function")] string SpecialFunction);

public sealed record LogRequest(
    [property: JsonPropertyName("logs")] IReadOnlyList<LogEntry> Logs);

public sealed record LogEntry(
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("level")] string? Level,
    [property: JsonPropertyName("created_at")] long? CreatedAt,
    [property: JsonPropertyName("battery_voltage")] double? BatteryVoltage,
    [property: JsonPropertyName("wifi_signal")] int? WifiSignal,
    [property: JsonPropertyName("firmware_version")] string? FirmwareVersion,
    [property: JsonPropertyName("refresh_rate")] int? RefreshRate,
    [property: JsonPropertyName("wake_reason")] string? WakeReason);
