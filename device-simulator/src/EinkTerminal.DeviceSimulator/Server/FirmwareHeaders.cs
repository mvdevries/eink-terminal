using System.Globalization;
using EinkTerminal.DeviceSimulator.Device;

namespace EinkTerminal.DeviceSimulator.Server;

public static class FirmwareHeaders
{
    public const string Id = "ID";
    public const string AccessToken = "Access-Token";
    public const string FirmwareVersion = "FW-Version";
    public const string Model = "Model";
    public const string RefreshRate = "Refresh-Rate";
    public const string BatteryVoltage = "Battery-Voltage";
    public const string Rssi = "RSSI";
    public const string Width = "Width";
    public const string Height = "Height";
    public const string UpdateSource = "Update-Source";
    public const string UserAgent = "ESP32HTTPClient";

    public static IReadOnlyList<KeyValuePair<string, string>> ForSetup(DeviceState state) =>
    [
        new(Id, state.Settings.MacAddress),
        new(FirmwareVersion, state.Settings.FirmwareVersion),
        new(Model, DeviceState.Model),
    ];

    public static IReadOnlyList<KeyValuePair<string, string>> ForDisplay(DeviceState state, WakeReason reason) =>
    [
        new(Id, state.Settings.MacAddress),
        new(AccessToken, state.Registration.ApiKey ?? string.Empty),
        new(RefreshRate, Format(state.Screen.RefreshRateSeconds)),
        new(BatteryVoltage, FormatVoltage(state.Settings.BatteryVoltage)),
        new(FirmwareVersion, state.Settings.FirmwareVersion),
        new(Rssi, Format(state.Settings.Rssi)),
        new(Width, Format(DeviceState.Width)),
        new(Height, Format(DeviceState.Height)),
        new(Model, DeviceState.Model),
        new(UpdateSource, reason.ToUpdateSource()),
    ];

    public static IReadOnlyList<KeyValuePair<string, string>> ForLog(DeviceState state) =>
    [
        new(Id, state.Settings.MacAddress),
        new(AccessToken, state.Registration.ApiKey ?? string.Empty),
    ];

    public static string FormatVoltage(double voltage) => voltage.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Format(int value) => value.ToString(CultureInfo.InvariantCulture);
}
