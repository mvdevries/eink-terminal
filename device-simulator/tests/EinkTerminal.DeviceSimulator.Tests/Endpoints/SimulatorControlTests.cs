using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Endpoints;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Endpoints;

public sealed class SimulatorControlTests
{
    [Test]
    [DisplayName("given a registered device when forgetting the registration then the api key is gone")]
    public async Task GivenARegisteredDeviceWhenForgettingTheRegistrationThenTheApiKeyIsGone()
    {
        await using var scenario = new SimulatorScenario();
        var control = CreateControl(scenario);

        control.ForgetRegistration();

        await Assert.That(scenario.State.Current.Registration.HasApiKey).IsFalse();
        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.None);
    }

    [Test]
    [DisplayName("given a registered device when the mac address changes then the registration is forgotten")]
    public async Task GivenARegisteredDeviceWhenTheMacAddressChangesThenTheRegistrationIsForgotten()
    {
        await using var scenario = new SimulatorScenario();
        var control = CreateControl(scenario);

        var errors = control.UpdateSettings(EmptyUpdate() with { MacAddress = "aa:bb:cc:00:11:33" });

        await Assert.That(errors.Count).IsEqualTo(0);
        await Assert.That(scenario.State.Current.Settings.MacAddress).IsEqualTo("AA:BB:CC:00:11:33");
        await Assert.That(scenario.State.Current.Registration.HasApiKey).IsFalse();
    }

    [Test]
    [DisplayName("given a registered device when only the battery changes then the registration is kept")]
    public async Task GivenARegisteredDeviceWhenOnlyTheBatteryChangesThenTheRegistrationIsKept()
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
    [DisplayName("given a setup retry interval when updating then it is stored")]
    public async Task GivenASetupRetryIntervalWhenUpdatingThenItIsStored()
    {
        await using var scenario = new SimulatorScenario();
        var control = CreateControl(scenario);

        var errors = control.UpdateSettings(EmptyUpdate() with { SetupRetrySeconds = 120 });

        await Assert.That(errors.Count).IsEqualTo(0);
        await Assert.That(scenario.State.Current.Settings.SetupRetrySeconds).IsEqualTo(120);
    }

    [Test]
    [DisplayName("given invalid settings when updating then errors are returned and nothing changes")]
    public async Task GivenInvalidSettingsWhenUpdatingThenErrorsAreReturnedAndNothingChanges()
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
    [DisplayName("given a registered device when reading the status then the access token is masked")]
    public async Task GivenARegisteredDeviceWhenReadingTheStatusThenTheAccessTokenIsMasked()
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
