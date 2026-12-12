using System.Globalization;
using System.Text.RegularExpressions;
using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Application.Features.Devices;

public static partial class DeviceTelemetry
{
    public const double EmptyBatteryVoltage = 3.0;
    public const double FullBatteryVoltage = 4.2;
    public const int MaxFirmwareVersionLength = 32;
    public const int MaxRefreshRateSeconds = 7 * 24 * 60 * 60;

    public static DeviceStatus FromHeaders(DeviceHeaders headers) => new(
        BatteryPercent: ParseBatteryPercent(headers.PercentCharged, headers.BatteryVoltage),
        WifiRssi: ParseRssi(headers.Rssi),
        FirmwareVersion: ParseFirmwareVersion(headers.FirmwareVersion),
        RefreshRateSeconds: ParseRefreshRate(headers.RefreshRate),
        SleepUntil: null);

    public static int? ParseBatteryPercent(string? percentCharged, string? voltage) =>
        ParsePercent(percentCharged) ?? PercentFromVoltage(voltage);

    public static int? ParseRssi(string? value) =>
        TryParseInt(value, out var rssi) && rssi is <= 0 and >= -127 ? rssi : null;

    public static int? ParseRefreshRate(string? value) =>
        TryParseInt(value, out var seconds) && seconds is > 0 and <= MaxRefreshRateSeconds ? seconds : null;

    public static string? ParseFirmwareVersion(string? value)
    {
        var trimmed = value?.Trim();
        return trimmed is { Length: > 0 and <= MaxFirmwareVersionLength } && FirmwareVersionPattern().IsMatch(trimmed)
            ? trimmed
            : null;
    }

    private static int? ParsePercent(string? value) =>
        TryParseDouble(value, out var percent) && percent is >= 0 and <= 100
            ? (int)Math.Round(percent, MidpointRounding.AwayFromZero)
            : null;

    private static int? PercentFromVoltage(string? value)
    {
        if (!TryParseDouble(value, out var voltage) || voltage is < 2.0 or > 5.5)
        {
            return null;
        }

        var fraction = (voltage - EmptyBatteryVoltage) / (FullBatteryVoltage - EmptyBatteryVoltage);
        return (int)Math.Round(Math.Clamp(fraction, 0, 1) * 100, MidpointRounding.AwayFromZero);
    }

    private static bool TryParseInt(string? value, out int result) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);

    private static bool TryParseDouble(string? value, out double result) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result) && double.IsFinite(result);

    [GeneratedRegex("^[A-Za-z0-9._+-]+$")]
    private static partial Regex FirmwareVersionPattern();
}
