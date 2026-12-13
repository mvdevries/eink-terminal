using System.Net;
using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Device;

public sealed class DeviceCycleTests
{
    [Test]
    public async Task given_an_unregistered_device_when_it_wakes_then_it_calls_setup_and_stores_the_api_key()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());

        await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        var registration = scenario.State.Current.Registration;
        await Assert.That(scenario.Server.RequestsTo("/api/setup").Count).IsEqualTo(1);
        await Assert.That(registration.ApiKey).IsEqualTo(StubServer.ApiKey);
        await Assert.That(registration.FriendlyId).IsEqualTo(StubServer.FriendlyId);
    }

    [Test]
    public async Task given_a_fresh_registration_when_the_display_shows_the_setup_image_then_the_device_is_pending()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());

        await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        var display = scenario.Server.RequestsTo("/api/display").Single();
        await Assert.That(display.Header("Access-Token")).IsEqualTo(StubServer.ApiKey);
        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.Pending);
    }

    [Test]
    public async Task given_a_pending_device_when_it_wakes_again_then_it_keeps_polling_without_a_new_setup()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());
        await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(scenario.Server.RequestsTo("/api/setup").Count).IsEqualTo(1);
        await Assert.That(scenario.Server.RequestsTo("/api/display").Count).IsEqualTo(2);
        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.Pending);
    }

    [Test]
    public async Task given_a_pending_device_when_the_server_serves_content_then_the_device_is_linked()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Display = () => StubServer.DisplayReply(StubServer.ContentFilename, 600);

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.Linked);
    }

    [Test]
    public async Task given_an_unknown_device_when_setup_returns_not_found_then_it_stays_unregistered_and_skips_display()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());
        scenario.Server.Setup = () => StubServer.Status(HttpStatusCode.NotFound);

        await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.None);
        await Assert.That(scenario.State.Current.LastError).IsNotNull();
        await Assert.That(scenario.Server.RequestsTo("/api/display").Count).IsEqualTo(0);
    }

    [Test]
    public async Task given_a_failed_setup_when_the_cycle_ends_then_the_device_retries_after_the_setup_retry_interval()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());
        scenario.Server.Setup = () => StubServer.Status(HttpStatusCode.NotFound);

        var sleep = await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(DeviceSettings.DefaultSetupRetrySeconds));
    }

    [Test]
    public async Task given_a_failed_setup_and_a_speed_factor_when_the_cycle_ends_then_the_setup_retry_is_scaled()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered(speedFactor: 10));
        scenario.Server.Setup = () => StubServer.Status(HttpStatusCode.InternalServerError);

        var sleep = await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(3));
    }

    [Test]
    [Arguments(WakeReason.Timer, "timer")]
    [Arguments(WakeReason.Button, "EXT1")]
    [Arguments(WakeReason.PowerCycle, "powercycle")]
    public async Task given_a_wake_reason_when_the_device_polls_then_the_display_request_carries_the_update_source(WakeReason reason, string expected)
    {
        await using var scenario = new SimulatorScenario();

        await scenario.Cycle.RunAsync(reason, CancellationToken.None);

        var display = scenario.Server.RequestsTo("/api/display").Single();
        await Assert.That(display.Header("Update-Source")).IsEqualTo(expected);
        await Assert.That(display.Header("ID")).IsEqualTo(DeviceSettings.DefaultMacAddress);
        await Assert.That(display.Header("Width")).IsEqualTo("800");
        await Assert.That(display.Header("Height")).IsEqualTo("480");
    }

    [Test]
    public async Task given_the_same_filename_when_the_device_polls_again_then_the_image_is_not_downloaded_again()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Display = () => StubServer.DisplayReply(StubServer.ContentFilename, 600);
        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(ImageRequests(scenario)).IsEqualTo(1);
        await Assert.That(scenario.State.Current.Screen.LastDownloadSkipped).IsTrue();
        await Assert.That(scenario.State.Current.Screen.ImageVersion).IsEqualTo(1);
    }

    [Test]
    public async Task given_a_new_filename_when_the_device_polls_then_the_new_image_is_downloaded()
    {
        await using var scenario = new SimulatorScenario();
        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);
        scenario.Server.Display = () => StubServer.DisplayReply(StubServer.ContentFilename, 600);

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(ImageRequests(scenario)).IsEqualTo(2);
        await Assert.That(scenario.State.Current.Screen.Filename).IsEqualTo(StubServer.ContentFilename);
        await Assert.That(scenario.State.Current.Screen.ImageVersion).IsEqualTo(2);
    }

    [Test]
    public async Task given_a_two_bit_png_when_it_is_downloaded_then_the_image_is_described()
    {
        await using var scenario = new SimulatorScenario();

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        var image = scenario.State.Current.Screen.Image!;
        await Assert.That(image.Format).IsEqualTo("PNG");
        await Assert.That(image.Width).IsEqualTo(800);
        await Assert.That(image.Height).IsEqualTo(480);
        await Assert.That(image.BitDepth).IsEqualTo(2);
    }

    [Test]
    public async Task given_a_refresh_rate_when_the_device_polls_then_it_sleeps_for_that_many_seconds()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Display = () => StubServer.DisplayReply(StubServer.ContentFilename, 600);

        var sleep = await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(600));
        await Assert.That(scenario.State.Current.Screen.RefreshRateSeconds).IsEqualTo(600);
    }

    [Test]
    public async Task given_a_speed_factor_when_the_device_polls_then_the_sleep_is_shortened()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Registered(speedFactor: 10));
        scenario.Server.Display = () => StubServer.DisplayReply(StubServer.ContentFilename, 600);

        var sleep = await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(60));
    }

    [Test]
    public async Task given_a_failed_image_download_when_the_device_polls_then_it_sends_an_error_log()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Image = () => StubServer.Status(HttpStatusCode.InternalServerError);

        await scenario.Cycle.RunAsync(WakeReason.Button, CancellationToken.None);

        var log = scenario.Server.RequestsTo("/api/log").Single();
        await Assert.That(log.Method).IsEqualTo("POST");
        await Assert.That(log.Header("Access-Token")).IsEqualTo(StubServer.ApiKey);
        await Assert.That(log.Body!.Contains("\"wake_reason\":\"EXT1\"", StringComparison.Ordinal)).IsTrue();
        await Assert.That(scenario.State.Current.LastError).IsNotNull();
    }

    [Test]
    public async Task given_an_image_larger_than_the_device_accepts_when_it_is_downloaded_then_it_is_rejected()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Image = () => StubServer.PngReply(TestImages.Oversized());

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(scenario.State.Current.Screen.ImageVersion).IsEqualTo(0);
        await Assert.That(scenario.Server.RequestsTo("/api/log").Count).IsEqualTo(1);
    }

    [Test]
    public async Task given_an_unauthorized_display_when_the_device_polls_then_it_keeps_the_key_and_sends_no_log()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Display = () => StubServer.Status(HttpStatusCode.Unauthorized);

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(scenario.State.Current.Registration.ApiKey).IsEqualTo(StubServer.ApiKey);
        await Assert.That(scenario.Server.RequestsTo("/api/log").Count).IsEqualTo(0);
        await Assert.That(scenario.State.Current.LastError).IsNotNull();
    }

    [Test]
    public async Task given_reset_firmware_when_the_device_polls_then_it_forgets_the_registration()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Display = () => StubServer.DisplayReply(StubServer.ContentFilename, 600, resetFirmware: true);

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(scenario.State.Current.Registration.HasApiKey).IsFalse();
        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.None);
    }

    private static int ImageRequests(SimulatorScenario scenario) =>
        scenario.Server.Requests.Count(request => request.Path.StartsWith("/api/images/", StringComparison.Ordinal));
}
