using System.Text.RegularExpressions;
using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Server;

namespace EinkTerminal.DeviceSimulator.Endpoints;

public sealed record SettingsUpdate(
    string? ServerUrl,
    string? MacAddress,
    string? FirmwareVersion,
    double? BatteryVoltage,
    int? Rssi,
    double? SpeedFactor,
    bool? SimulateBatteryDrain,
    int? SetupRetrySeconds = null);

public static partial class SettingsValidator
{
    public const double MinBatteryVoltage = 2.5;
    public const double MaxBatteryVoltage = 4.5;
    public const int MinRssi = -127;
    public const int MaxRssi = 0;
    public const int MaxFirmwareVersionLength = 32;
    public const int MinSetupRetrySeconds = 1;
    public const int MaxSetupRetrySeconds = 86_400;

    public static bool IsValidMacAddress(string? macAddress) =>
        macAddress is not null && MacAddressPattern().IsMatch(macAddress.Trim());

    public static string NormalizeMacAddress(string macAddress) => macAddress.Trim().ToUpperInvariant();

    public static Dictionary<string, string[]> Validate(SettingsUpdate update)
    {
        var errors = new Dictionary<string, string[]>();
        AddErrorIf(errors, update.ServerUrl is not null && !ServerUri.IsValidServerUrl(update.ServerUrl), "serverUrl", "Use an absolute http or https URL.");
        AddErrorIf(errors, update.MacAddress is not null && !IsValidMacAddress(update.MacAddress), "macAddress", "Use the format AA:BB:CC:DD:EE:FF.");
        AddErrorIf(errors, update.FirmwareVersion is not null && !IsValidFirmwareVersion(update.FirmwareVersion), "firmwareVersion", "Use letters, digits, dots and dashes (max 32).");
        AddErrorIf(errors, update.BatteryVoltage is { } voltage && !IsInRange(voltage, MinBatteryVoltage, MaxBatteryVoltage), "batteryVoltage", $"Use a value between {MinBatteryVoltage} and {MaxBatteryVoltage}.");
        AddErrorIf(errors, update.Rssi is < MinRssi or > MaxRssi, "rssi", $"Use a value between {MinRssi} and {MaxRssi}.");
        AddErrorIf(errors, update.SpeedFactor is { } speed && !IsInRange(speed, SleepDuration.MinSpeedFactor, SleepDuration.MaxSpeedFactor), "speedFactor", $"Use a value between {SleepDuration.MinSpeedFactor} and {SleepDuration.MaxSpeedFactor}.");
        AddErrorIf(errors, update.SetupRetrySeconds is < MinSetupRetrySeconds or > MaxSetupRetrySeconds, "setupRetrySeconds", $"Use a value between {MinSetupRetrySeconds} and {MaxSetupRetrySeconds}.");
        return errors;
    }

    public static DeviceSettings Apply(DeviceSettings settings, SettingsUpdate update) => settings with
    {
        ServerUrl = update.ServerUrl?.Trim().TrimEnd('/') ?? settings.ServerUrl,
        MacAddress = update.MacAddress is null ? settings.MacAddress : NormalizeMacAddress(update.MacAddress),
        FirmwareVersion = update.FirmwareVersion?.Trim() ?? settings.FirmwareVersion,
        BatteryVoltage = update.BatteryVoltage ?? settings.BatteryVoltage,
        Rssi = update.Rssi ?? settings.Rssi,
        SpeedFactor = update.SpeedFactor ?? settings.SpeedFactor,
        SimulateBatteryDrain = update.SimulateBatteryDrain ?? settings.SimulateBatteryDrain,
        SetupRetrySeconds = update.SetupRetrySeconds ?? settings.SetupRetrySeconds,
    };

    private static bool IsValidFirmwareVersion(string value)
    {
        var trimmed = value.Trim();
        return trimmed.Length is > 0 and <= MaxFirmwareVersionLength && FirmwareVersionPattern().IsMatch(trimmed);
    }

    private static bool IsInRange(double value, double min, double max) => double.IsFinite(value) && value >= min && value <= max;

    private static void AddErrorIf(Dictionary<string, string[]> errors, bool invalid, string field, string message)
    {
        if (invalid)
        {
            errors[field] = [message];
        }
    }

    [GeneratedRegex("^[0-9A-Fa-f]{2}(:[0-9A-Fa-f]{2}){5}$")]
    private static partial Regex MacAddressPattern();

    [GeneratedRegex("^[A-Za-z0-9._+-]+$")]
    private static partial Regex FirmwareVersionPattern();
}
