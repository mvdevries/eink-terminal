using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Server;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Server;

public sealed class FirmwareHeadersTests
{
    [Test]
    [DisplayName("given a wake reason when building display headers then update source matches the firmware")]
    [Arguments(WakeReason.Timer, "timer")]
    [Arguments(WakeReason.Button, "EXT1")]
    [Arguments(WakeReason.PowerCycle, "powercycle")]
    [Arguments(WakeReason.Manual, "timer")]
    public async Task GivenAWakeReasonWhenBuildingDisplayHeadersThenUpdateSourceMatchesTheFirmware(WakeReason reason, string expected)
    {
        var state = SimulatorScenario.Registered();

        var headers = ToDictionary(FirmwareHeaders.ForDisplay(state, reason));

        await Assert.That(headers["Update-Source"]).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given a registered device when building display headers then all firmware headers are present")]
    public async Task GivenARegisteredDeviceWhenBuildingDisplayHeadersThenAllFirmwareHeadersArePresent()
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
    [DisplayName("given a new device when building setup headers then only id firmware and model are sent")]
    public async Task GivenANewDeviceWhenBuildingSetupHeadersThenOnlyIdFirmwareAndModelAreSent()
    {
        var state = SimulatorScenario.Unregistered();

        var headers = ToDictionary(FirmwareHeaders.ForSetup(state));

        await Assert.That(headers.Count).IsEqualTo(3);
        await Assert.That(headers["ID"]).IsEqualTo(DeviceSettings.DefaultMacAddress);
        await Assert.That(headers["FW-Version"]).IsEqualTo(DeviceSettings.DefaultFirmwareVersion);
        await Assert.That(headers["Model"]).IsEqualTo("og");
    }

    [Test]
    [DisplayName("given a registered device when building log headers then id and access token are sent")]
    public async Task GivenARegisteredDeviceWhenBuildingLogHeadersThenIdAndAccessTokenAreSent()
    {
        var state = SimulatorScenario.Registered();

        var headers = ToDictionary(FirmwareHeaders.ForLog(state));

        await Assert.That(headers["ID"]).IsEqualTo(DeviceSettings.DefaultMacAddress);
        await Assert.That(headers["Access-Token"]).IsEqualTo(StubServer.ApiKey);
    }

    private static Dictionary<string, string> ToDictionary(IReadOnlyList<KeyValuePair<string, string>> headers) =>
        headers.ToDictionary(header => header.Key, header => header.Value);
}
