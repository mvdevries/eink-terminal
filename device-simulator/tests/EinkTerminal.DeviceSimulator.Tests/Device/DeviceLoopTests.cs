using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Device;

public sealed class DeviceLoopTests
{
    [Test]
    [DisplayName("given a fresh start when the loop runs then the first display call is a powercycle")]
    public async Task GivenAFreshStartWhenTheLoopRunsThenTheFirstDisplayCallIsAPowercycle()
    {
        await using var scenario = new SimulatorScenario();

        await scenario.StartLoopAsync();
        await scenario.WaitForDisplayCallsAsync(1);

        var display = scenario.Server.RequestsTo("/api/display").Single();
        await Assert.That(display.Header("Update-Source")).IsEqualTo("powercycle");
    }

    [Test]
    [DisplayName("given a sleeping device when the refresh time passes then it wakes with timer")]
    public async Task GivenASleepingDeviceWhenTheRefreshTimePassesThenItWakesWithTimer()
    {
        await using var scenario = new SimulatorScenario();
        await scenario.StartLoopAsync();
        await scenario.WaitUntilAsleepAsync();

        scenario.Time.Advance(TimeSpan.FromSeconds(StubServer.PendingRefreshRate));
        await scenario.WaitForDisplayCallsAsync(2);

        var display = scenario.Server.RequestsTo("/api/display")[1];
        await Assert.That(display.Header("Update-Source")).IsEqualTo("timer");
    }

    [Test]
    [DisplayName("given a speed factor when the device goes to sleep then the next wake is scaled")]
    public async Task GivenASpeedFactorWhenTheDeviceGoesToSleepThenTheNextWakeIsScaled()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Registered(speedFactor: 10));

        await scenario.StartLoopAsync();
        await scenario.WaitUntilAsleepAsync();

        var expected = ManualTimeProvider.DefaultStart + TimeSpan.FromSeconds(StubServer.PendingRefreshRate / 10.0);
        await Assert.That(scenario.State.Current.NextWakeAt).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given a sleeping device when the button is pressed then it wakes immediately with ext1")]
    public async Task GivenASleepingDeviceWhenTheButtonIsPressedThenItWakesImmediatelyWithExt1()
    {
        await using var scenario = new SimulatorScenario();
        await scenario.StartLoopAsync();
        await scenario.WaitUntilAsleepAsync();

        scenario.WakeSignal.Request(WakeReason.Button);
        await scenario.WaitForDisplayCallsAsync(2);

        var display = scenario.Server.RequestsTo("/api/display")[1];
        await Assert.That(display.Header("Update-Source")).IsEqualTo("EXT1");
        await Assert.That(scenario.Time.GetUtcNow()).IsEqualTo(ManualTimeProvider.DefaultStart);
    }

    [Test]
    [DisplayName("given a sleeping device when it is restarted then it wakes with powercycle")]
    public async Task GivenASleepingDeviceWhenItIsRestartedThenItWakesWithPowercycle()
    {
        await using var scenario = new SimulatorScenario();
        await scenario.StartLoopAsync();
        await scenario.WaitUntilAsleepAsync();
        scenario.Time.Advance(TimeSpan.FromSeconds(StubServer.PendingRefreshRate));
        await scenario.WaitForDisplayCallsAsync(2);
        await scenario.WaitUntilAsleepAsync();

        scenario.WakeSignal.Request(WakeReason.PowerCycle);
        await scenario.WaitForDisplayCallsAsync(3);

        var display = scenario.Server.RequestsTo("/api/display")[2];
        await Assert.That(display.Header("Update-Source")).IsEqualTo("powercycle");
        await Assert.That(scenario.State.Current.LastWake!.Reason).IsEqualTo(WakeReason.PowerCycle);
    }
}
