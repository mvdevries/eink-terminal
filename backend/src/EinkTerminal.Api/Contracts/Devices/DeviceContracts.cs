using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Api.Contracts.Devices;

public sealed record DeviceResponse(
    Guid Id,
    string MacAddress,
    string? Name,
    string Model,
    string FriendlyId,
    PairingStatus PairingStatus,
    int? BatteryPercent,
    int? WifiRssi,
    string? FirmwareVersion,
    int? RefreshRateSeconds,
    DateTimeOffset? LastSeenAt,
    DateTimeOffset? SleepUntil,
    Guid? ScheduleId);

public sealed record ClaimDeviceRequest(string Name);

public sealed record UpdateDeviceRequest(string Name);

public sealed record DeviceLogResponse(Guid Id, DateTimeOffset Timestamp, string Level, string Message);

public sealed record CurrentDisplayResponse(
    Guid? RenderId,
    string? Filename,
    DateTimeOffset? RenderedAt,
    int RefreshRateSeconds,
    string Kind,
    DateTimeOffset? SleepUntil);
