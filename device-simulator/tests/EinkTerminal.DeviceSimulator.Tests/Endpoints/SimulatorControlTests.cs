using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Endpoints;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Endpoints;

public sealed class SimulatorControlTests
{
    [Test]
    public async Task given_a_registered_device_when_forgetting_the_registration_then_the_api_key_is_gone()
    {
        await using var scenario = new SimulatorScenario();
        var control = CreateControl(scenario);

        control.ForgetRegistration();

        await Assert.That(scenario.State.Current.Registration.HasApiKey).IsFalse();
        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.None);
    }

    [Test]
    public async Task given_a_registered_device_when_the_mac_address_changes_then_the_registration_is_forgotten()
    {
        await using var scenario = new SimulatorScenario();
        var control = CreateControl(scenario);

        var errors = control.UpdateSettings(EmptyUpdate() with { MacAddress = "aa:bb:cc:00:11:33" });

        await Assert.That(errors.Count).IsEqualTo(0);
        await Assert.That(scenario.State.Current.Settings.MacAddress).IsEqualTo("AA:BB:CC:00:11:33");
        await Assert.That(scenario.State.Current.Registration.HasApiKey).IsFalse();
    }

    [Test]
    public async Task given_a_registered_device_when_only_the_battery_changes_then_the_registration_is_kept()
    {
        await using var scenario = new SimulatorScenario();
        var control = CreateControl(scenario);

        control.UpdateSettings(EmptyUpdate() with { BatteryVoltage = 3.7, Rssi = -70, SpeedFactor = 60 });

        await Assert.That(scenario.State.Current.Settings.BatteryVoltage).IsEqualTo(3.7);
        await Assert.That(scenario.State.Current.Settings.Rssi).IsEqualTo(-70);
        await Assert.That(scenario.State.Current.Settings.SpeedFactor).IsEqualTo(60);
        await Assert.That(scenario.State.Current.Registration.HasApiKey).IsTrue();
    }

    [Test]
    public async Task given_a_setup_retry_interval_when_updating_then_it_is_stored()
    {
        await using var scenario = new SimulatorScenario();
        var control = CreateControl(scenario);

        var errors = control.UpdateSettings(EmptyUpdate() with { SetupRetrySeconds = 120 });

        await Assert.That(errors.Count).IsEqualTo(0);
        await Assert.That(scenario.State.Current.Settings.SetupRetrySeconds).IsEqualTo(120);
    }

    [Test]
    public async Task given_invalid_settings_when_updating_then_errors_are_returned_and_nothing_changes()
    {
        await using var scenario = new SimulatorScenario();
        var control = CreateControl(scenario);
        var before = scenario.State.Current.Settings;

        var errors = control.UpdateSettings(EmptyUpdate() with { ServerUrl = "ftp://localhost", MacAddress = "not-a-mac", Rssi = 10, SpeedFactor = 0, SetupRetrySeconds = 0 });

        await Assert.That(errors.ContainsKey("serverUrl")).IsTrue();
        await Assert.That(errors.ContainsKey("macAddress")).IsTrue();
        await Assert.That(errors.ContainsKey("rssi")).IsTrue();
        await Assert.That(errors.ContainsKey("speedFactor")).IsTrue();
        await Assert.That(errors.ContainsKey("setupRetrySeconds")).IsTrue();
        await Assert.That(scenario.State.Current.Settings).IsEqualTo(before);
    }

    [Test]
    public async Task given_a_registered_device_when_reading_the_status_then_the_access_token_is_masked()
    {
        await using var scenario = new SimulatorScenario();
        var control = CreateControl(scenario);

        var status = control.Status();

        await Assert.That(status.AccessToken).IsEqualTo("••••0001");
    }

    private static SimulatorControl CreateControl(SimulatorScenario scenario) =>
        new(scenario.State, scenario.WakeSignal, scenario.RequestLog);

    private static SettingsUpdate EmptyUpdate() => new(null, null, null, null, null, null, null);
}
