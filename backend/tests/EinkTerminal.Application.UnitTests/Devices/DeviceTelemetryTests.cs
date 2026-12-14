using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class DeviceTelemetryTests
{
    [Test]
    [DisplayName("given all status headers when read then the status is complete")]
    public async Task GivenAllStatusHeadersWhenReadThenTheStatusIsComplete()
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
    [DisplayName("given underscore status headers when read then the status is complete")]
    public async Task GivenUnderscoreStatusHeadersWhenReadThenTheStatusIsComplete()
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
    [DisplayName("given no status headers when read then every field is unknown")]
    public async Task GivenNoStatusHeadersWhenReadThenEveryFieldIsUnknown()
    {
        var status = DeviceTelemetry.FromHeaders(DeviceHeaders.From([]));

        await Assert.That(status.BatteryPercent).IsNull();
        await Assert.That(status.WifiRssi).IsNull();
        await Assert.That(status.FirmwareVersion).IsNull();
        await Assert.That(status.RefreshRateSeconds).IsNull();
    }

    [Test]
    [DisplayName("given a battery voltage when converted then it maps linearly between empty and full")]
    [Arguments("3.0", 0)]
    [Arguments("3.6", 50)]
    [Arguments("4.2", 100)]
    [Arguments("2.5", 0)]
    [Arguments("4.9", 100)]
    public async Task GivenABatteryVoltageWhenConvertedThenItMapsLinearlyBetweenEmptyAndFull(string voltage, int expected)
    {
        var percent = DeviceTelemetry.ParseBatteryPercent(null, voltage);

        await Assert.That(percent).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given percent charged and voltage when converted then percent charged wins")]
    public async Task GivenPercentChargedAndVoltageWhenConvertedThenPercentChargedWins()
    {
        var percent = DeviceTelemetry.ParseBatteryPercent("40", "4.2");

        await Assert.That(percent).IsEqualTo(40);
    }

    [Test]
    [DisplayName("given an unusable voltage when converted then the battery is unknown")]
    [Arguments("abc")]
    [Arguments("")]
    [Arguments("NaN")]
    [Arguments("1.0")]
    [Arguments("9.9")]
    public async Task GivenAnUnusableVoltageWhenConvertedThenTheBatteryIsUnknown(string voltage)
    {
        var percent = DeviceTelemetry.ParseBatteryPercent(null, voltage);

        await Assert.That(percent).IsNull();
    }

    [Test]
    [DisplayName("given an out of range percent and no voltage when converted then the battery is unknown")]
    [Arguments("-1")]
    [Arguments("101")]
    [Arguments("lots")]
    public async Task GivenAnOutOfRangePercentAndNoVoltageWhenConvertedThenTheBatteryIsUnknown(string percentCharged)
    {
        var percent = DeviceTelemetry.ParseBatteryPercent(percentCharged, null);

        await Assert.That(percent).IsNull();
    }

    [Test]
    [DisplayName("given a plausible rssi when parsed then it is kept")]
    [Arguments("-70", -70)]
    [Arguments("0", 0)]
    [Arguments("-127", -127)]
    public async Task GivenAPlausibleRssiWhenParsedThenItIsKept(string value, int expected)
    {
        await Assert.That(DeviceTelemetry.ParseRssi(value)).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given an implausible rssi when parsed then it is ignored")]
    [Arguments("30")]
    [Arguments("-200")]
    [Arguments("strong")]
    [Arguments(null)]
    public async Task GivenAnImplausibleRssiWhenParsedThenItIsIgnored(string? value)
    {
        await Assert.That(DeviceTelemetry.ParseRssi(value)).IsNull();
    }

    [Test]
    [DisplayName("given an implausible refresh rate when parsed then it is ignored")]
    [Arguments("0")]
    [Arguments("-5")]
    [Arguments("99999999")]
    [Arguments("soon")]
    public async Task GivenAnImplausibleRefreshRateWhenParsedThenItIsIgnored(string value)
    {
        await Assert.That(DeviceTelemetry.ParseRefreshRate(value)).IsNull();
    }

    [Test]
    [DisplayName("given a firmware version when parsed then only safe values are kept")]
    [Arguments("1.6.0", "1.6.0")]
    [Arguments("  1.6.0-rc1 ", "1.6.0-rc1")]
    [Arguments("<script>", null)]
    [Arguments("has space", null)]
    [Arguments("", null)]
    public async Task GivenAFirmwareVersionWhenParsedThenOnlySafeValuesAreKept(string value, string? expected)
    {
        await Assert.That(DeviceTelemetry.ParseFirmwareVersion(value)).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given a too long firmware version when parsed then it is ignored")]
    public async Task GivenATooLongFirmwareVersionWhenParsedThenItIsIgnored()
    {
        var version = new string('1', DeviceTelemetry.MaxFirmwareVersionLength + 1);

        await Assert.That(DeviceTelemetry.ParseFirmwareVersion(version)).IsNull();
    }

    private static KeyValuePair<string, string?> Header(string name, string? value) => new(name, value);
}
