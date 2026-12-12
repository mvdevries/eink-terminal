using System.Text.RegularExpressions;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Domain.Devices;

public sealed partial class Device : AggregateRoot<DeviceId>
{
    public const int MaxNameLength = 100;
    public const string DefaultModel = "og";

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

    public static Result<string> NormalizeMacAddress(string? macAddress)
    {
        var candidate = macAddress?.Trim().Replace('-', ':').ToUpperInvariant() ?? string.Empty;
        return MacAddressPattern().IsMatch(candidate)
            ? candidate
            : Error.Invalid("device.mac_address_invalid", "The MAC address is not valid.");
    }

    public static Result<Device> Provision(
        string? macAddress,
        string? model,
        string protectedAccessToken,
        string friendlyId,
        DateTimeOffset now)
    {
        var mac = NormalizeMacAddress(macAddress);
        if (mac.IsFailure)
        {
            return mac.Error;
        }

        return new Device
        {
            Id = DeviceId.New(),
            MacAddress = mac.Value,
            Model = NormalizeModel(model),
            Pairing = new Pairing(protectedAccessToken, friendlyId, PairingStatus.Pending),
            LastSeenAt = now,
        };
    }

    public Result Claim(string? name)
    {
        if (Pairing.Status == PairingStatus.Claimed)
        {
            return Error.Conflict("device.already_claimed", "The device is already claimed.");
        }

        var validName = ValidateName(name);
        if (validName.IsFailure)
        {
            return validName.Error;
        }

        Name = validName.Value;
        Pairing = Pairing with { Status = PairingStatus.Claimed };
        return Result.Success();
    }

    public Result Rename(string? name)
    {
        var validName = ValidateName(name);
        if (validName.IsFailure)
        {
            return validName.Error;
        }

        Name = validName.Value;
        return Result.Success();
    }

    public void AttachSchedule(ScheduleId scheduleId) => ScheduleId = scheduleId;

    public void RecordContact(DeviceStatus reported, DateTimeOffset now)
    {
        Status = Status.Merge(reported);
        LastSeenAt = now;
    }

    public static string NormalizeModel(string? model)
    {
        var candidate = model?.Trim().ToLowerInvariant() ?? string.Empty;
        return ModelPattern().IsMatch(candidate) ? candidate : DefaultModel;
    }

    private static Result<string> ValidateName(string? name)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return Error.Invalid("device.name_required", "A device name is required.");
        }

        return trimmed.Length > MaxNameLength
            ? Error.Invalid("device.name_too_long", $"A device name can have at most {MaxNameLength} characters.")
            : trimmed;
    }

    [GeneratedRegex("^[0-9A-F]{2}(:[0-9A-F]{2}){5}$")]
    private static partial Regex MacAddressPattern();

    [GeneratedRegex("^[a-z0-9._-]{1,32}$")]
    private static partial Regex ModelPattern();
}
