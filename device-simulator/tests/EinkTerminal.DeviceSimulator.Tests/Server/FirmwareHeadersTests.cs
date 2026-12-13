using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Server;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Server;

public sealed class FirmwareHeadersTests
{
    [Test]
    [Arguments(WakeReason.Timer, "timer")]
    [Arguments(WakeReason.Button, "EXT1")]
    [Arguments(WakeReason.PowerCycle, "powercycle")]
    [Arguments(WakeReason.Manual, "timer")]
    public async Task given_a_wake_reason_when_building_display_headers_then_update_source_matches_the_firmware(WakeReason reason, string expected)
    {
        var state = SimulatorScenario.Registered();

        var headers = ToDictionary(FirmwareHeaders.ForDisplay(state, reason));

        await Assert.That(headers["Update-Source"]).IsEqualTo(expected);
    }

    [Test]
    public async Task given_a_registered_device_when_building_display_headers_then_all_firmware_headers_are_present()
    {
        var state = SimulatorScenario.Registered();

        var headers = ToDictionary(FirmwareHeaders.ForDisplay(state, WakeReason.Timer));

        await Assert.That(headers["ID"]).IsEqualTo(DeviceSettings.DefaultMacAddress);
        await Assert.That(headers["Access-Token"]).IsEqualTo(StubServer.ApiKey);
        await Assert.That(headers["Refresh-Rate"]).IsEqualTo("900");
        await Assert.That(headers["Battery-Voltage"]).IsEqualTo("4.05");
        await Assert.That(headers["FW-Version"]).IsEqualTo(DeviceSettings.DefaultFirmwareVersion);
        await Assert.That(headers["RSSI"]).IsEqualTo("-58");
        await Assert.That(headers["Width"]).IsEqualTo("800");
        await Assert.That(headers["Height"]).IsEqualTo("480");
        await Assert.That(headers["Model"]).IsEqualTo("og");
    }

    [Test]
    public async Task given_a_new_device_when_building_setup_headers_then_only_id_firmware_and_model_are_sent()
    {
        var state = SimulatorScenario.Unregistered();

        var headers = ToDictionary(FirmwareHeaders.ForSetup(state));

        await Assert.That(headers.Count).IsEqualTo(3);
        await Assert.That(headers["ID"]).IsEqualTo(DeviceSettings.DefaultMacAddress);
        await Assert.That(headers["FW-Version"]).IsEqualTo(DeviceSettings.DefaultFirmwareVersion);
        await Assert.That(headers["Model"]).IsEqualTo("og");
    }

    [Test]
    public async Task given_a_registered_device_when_building_log_headers_then_id_and_access_token_are_sent()
    {
        var state = SimulatorScenario.Registered();

        var headers = ToDictionary(FirmwareHeaders.ForLog(state));

        await Assert.That(headers["ID"]).IsEqualTo(DeviceSettings.DefaultMacAddress);
        await Assert.That(headers["Access-Token"]).IsEqualTo(StubServer.ApiKey);
    }

    private static Dictionary<string, string> ToDictionary(IReadOnlyList<KeyValuePair<string, string>> headers) =>
        headers.ToDictionary(header => header.Key, header => header.Value);
}
