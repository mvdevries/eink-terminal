using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Device;

public sealed class DeviceLoopTests
{
    [Test]
    public async Task given_a_fresh_start_when_the_loop_runs_then_the_first_display_call_is_a_powercycle()
    {
        await using var scenario = new SimulatorScenario();

        await scenario.StartLoopAsync();
        await scenario.WaitForDisplayCallsAsync(1);

        var display = scenario.Server.RequestsTo("/api/display").Single();
        await Assert.That(display.Header("Update-Source")).IsEqualTo("powercycle");
    }

    [Test]
    public async Task given_a_sleeping_device_when_the_refresh_time_passes_then_it_wakes_with_timer()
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
    public async Task given_a_speed_factor_when_the_device_goes_to_sleep_then_the_next_wake_is_scaled()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Registered(speedFactor: 10));

        await scenario.StartLoopAsync();
        await scenario.WaitUntilAsleepAsync();

        var expected = ManualTimeProvider.DefaultStart + TimeSpan.FromSeconds(StubServer.PendingRefreshRate / 10.0);
        await Assert.That(scenario.State.Current.NextWakeAt).IsEqualTo(expected);
    }

    [Test]
    public async Task given_a_sleeping_device_when_the_button_is_pressed_then_it_wakes_immediately_with_ext1()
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
    public async Task given_a_sleeping_device_when_it_is_restarted_then_it_wakes_with_powercycle()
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
