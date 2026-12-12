using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class DeviceTelemetryTests
{
    [Test]
    public async Task Given_all_status_headers_when_read_then_the_status_is_complete()
    {
        var headers = DeviceHeaders.From(
        [
            Header("Percent-Charged", "82"),
            Header("RSSI", "-61"),
            Header("FW-Version", "1.6.0"),
            Header("Refresh-Rate", "900"),
        ]);

        var status = DeviceTelemetry.FromHeaders(headers);

        await Assert.That(status.BatteryPercent).IsEqualTo(82);
        await Assert.That(status.WifiRssi).IsEqualTo(-61);
        await Assert.That(status.FirmwareVersion).IsEqualTo("1.6.0");
        await Assert.That(status.RefreshRateSeconds).IsEqualTo(900);
        await Assert.That(status.SleepUntil).IsNull();
    }

    [Test]
    public async Task Given_underscore_status_headers_when_read_then_the_status_is_complete()
    {
        var headers = DeviceHeaders.From(
        [
            Header("PERCENT_CHARGED", "55"),
            Header("Refresh_Rate", "1800"),
            Header("FW_Version", "1.5.2"),
        ]);

        var status = DeviceTelemetry.FromHeaders(headers);

        await Assert.That(status.BatteryPercent).IsEqualTo(55);
        await Assert.That(status.RefreshRateSeconds).IsEqualTo(1800);
        await Assert.That(status.FirmwareVersion).IsEqualTo("1.5.2");
    }

    [Test]
    public async Task Given_no_status_headers_when_read_then_every_field_is_unknown()
    {
        var status = DeviceTelemetry.FromHeaders(DeviceHeaders.From([]));

        await Assert.That(status.BatteryPercent).IsNull();
        await Assert.That(status.WifiRssi).IsNull();
        await Assert.That(status.FirmwareVersion).IsNull();
        await Assert.That(status.RefreshRateSeconds).IsNull();
    }

    [Test]
    [Arguments("3.0", 0)]
    [Arguments("3.6", 50)]
    [Arguments("4.2", 100)]
    [Arguments("2.5", 0)]
    [Arguments("4.9", 100)]
    public async Task Given_a_battery_voltage_when_converted_then_it_maps_linearly_between_empty_and_full(string voltage, int expected)
    {
        var percent = DeviceTelemetry.ParseBatteryPercent(null, voltage);

        await Assert.That(percent).IsEqualTo(expected);
    }

    [Test]
    public async Task Given_percent_charged_and_voltage_when_converted_then_percent_charged_wins()
    {
        var percent = DeviceTelemetry.ParseBatteryPercent("40", "4.2");

        await Assert.That(percent).IsEqualTo(40);
    }

    [Test]
    [Arguments("abc")]
    [Arguments("")]
    [Arguments("NaN")]
    [Arguments("1.0")]
    [Arguments("9.9")]
    public async Task Given_an_unusable_voltage_when_converted_then_the_battery_is_unknown(string voltage)
    {
        var percent = DeviceTelemetry.ParseBatteryPercent(null, voltage);

        await Assert.That(percent).IsNull();
    }

    [Test]
    [Arguments("-1")]
    [Arguments("101")]
    [Arguments("lots")]
    public async Task Given_an_out_of_range_percent_and_no_voltage_when_converted_then_the_battery_is_unknown(string percentCharged)
    {
        var percent = DeviceTelemetry.ParseBatteryPercent(percentCharged, null);

        await Assert.That(percent).IsNull();
    }

    [Test]
    [Arguments("-70", -70)]
    [Arguments("0", 0)]
    [Arguments("-127", -127)]
    public async Task Given_a_plausible_rssi_when_parsed_then_it_is_kept(string value, int expected)
    {
        await Assert.That(DeviceTelemetry.ParseRssi(value)).IsEqualTo(expected);
    }

    [Test]
    [Arguments("30")]
    [Arguments("-200")]
    [Arguments("strong")]
    [Arguments(null)]
    public async Task Given_an_implausible_rssi_when_parsed_then_it_is_ignored(string? value)
    {
        await Assert.That(DeviceTelemetry.ParseRssi(value)).IsNull();
    }

    [Test]
    [Arguments("0")]
    [Arguments("-5")]
    [Arguments("99999999")]
    [Arguments("soon")]
    public async Task Given_an_implausible_refresh_rate_when_parsed_then_it_is_ignored(string value)
    {
        await Assert.That(DeviceTelemetry.ParseRefreshRate(value)).IsNull();
    }

    [Test]
    [Arguments("1.6.0", "1.6.0")]
    [Arguments("  1.6.0-rc1 ", "1.6.0-rc1")]
    [Arguments("<script>", null)]
    [Arguments("has space", null)]
    [Arguments("", null)]
    public async Task Given_a_firmware_version_when_parsed_then_only_safe_values_are_kept(string value, string? expected)
    {
        await Assert.That(DeviceTelemetry.ParseFirmwareVersion(value)).IsEqualTo(expected);
    }

    [Test]
    public async Task Given_a_too_long_firmware_version_when_parsed_then_it_is_ignored()
    {
        var version = new string('1', DeviceTelemetry.MaxFirmwareVersionLength + 1);

        await Assert.That(DeviceTelemetry.ParseFirmwareVersion(version)).IsNull();
    }

    private static KeyValuePair<string, string?> Header(string name, string? value) => new(name, value);
}
