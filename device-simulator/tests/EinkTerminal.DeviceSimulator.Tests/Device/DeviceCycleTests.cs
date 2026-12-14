using System.Net;
using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Device;

public sealed class DeviceCycleTests
{
    [Test]
    [DisplayName("given an unregistered device when it wakes then it calls setup and stores the api key")]
    public async Task GivenAnUnregisteredDeviceWhenItWakesThenItCallsSetupAndStoresTheApiKey()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());

        await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        var registration = scenario.State.Current.Registration;
        await Assert.That(scenario.Server.RequestsTo("/api/setup").Count).IsEqualTo(1);
        await Assert.That(registration.ApiKey).IsEqualTo(StubServer.ApiKey);
        await Assert.That(registration.FriendlyId).IsEqualTo(StubServer.FriendlyId);
    }

    [Test]
    [DisplayName("given a fresh registration when the display shows the setup image then the device is pending")]
    public async Task GivenAFreshRegistrationWhenTheDisplayShowsTheSetupImageThenTheDeviceIsPending()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());

        await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        var display = scenario.Server.RequestsTo("/api/display").Single();
        await Assert.That(display.Header("Access-Token")).IsEqualTo(StubServer.ApiKey);
        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.Pending);
    }

    [Test]
    [DisplayName("given a pending device when it wakes again then it keeps polling without a new setup")]
    public async Task GivenAPendingDeviceWhenItWakesAgainThenItKeepsPollingWithoutANewSetup()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());
        await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(scenario.Server.RequestsTo("/api/setup").Count).IsEqualTo(1);
        await Assert.That(scenario.Server.RequestsTo("/api/display").Count).IsEqualTo(2);
        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.Pending);
    }

    [Test]
    [DisplayName("given a pending device when the server serves content then the device is linked")]
    public async Task GivenAPendingDeviceWhenTheServerServesContentThenTheDeviceIsLinked()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Display = () => StubServer.DisplayReply(StubServer.ContentFilename, 600);

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.Linked);
    }

    [Test]
    [DisplayName("given an unknown device when setup returns not found then it stays unregistered and skips display")]
    public async Task GivenAnUnknownDeviceWhenSetupReturnsNotFoundThenItStaysUnregisteredAndSkipsDisplay()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());
        scenario.Server.Setup = () => StubServer.Status(HttpStatusCode.NotFound);

        await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        await Assert.That(scenario.State.Current.Registration.Status).IsEqualTo(RegistrationStatus.None);
        await Assert.That(scenario.State.Current.LastError).IsNotNull();
        await Assert.That(scenario.Server.RequestsTo("/api/display").Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a failed setup when the cycle ends then the device retries after the setup retry interval")]
    public async Task GivenAFailedSetupWhenTheCycleEndsThenTheDeviceRetriesAfterTheSetupRetryInterval()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered());
        scenario.Server.Setup = () => StubServer.Status(HttpStatusCode.NotFound);

        var sleep = await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(DeviceSettings.DefaultSetupRetrySeconds));
    }

    [Test]
    [DisplayName("given a failed setup and a speed factor when the cycle ends then the setup retry is scaled")]
    public async Task GivenAFailedSetupAndASpeedFactorWhenTheCycleEndsThenTheSetupRetryIsScaled()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Unregistered(speedFactor: 10));
        scenario.Server.Setup = () => StubServer.Status(HttpStatusCode.InternalServerError);

        var sleep = await scenario.Cycle.RunAsync(WakeReason.PowerCycle, CancellationToken.None);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(3));
    }

    [Test]
    [DisplayName("given a wake reason when the device polls then the display request carries the update source")]
    [Arguments(WakeReason.Timer, "timer")]
    [Arguments(WakeReason.Button, "EXT1")]
    [Arguments(WakeReason.PowerCycle, "powercycle")]
    public async Task GivenAWakeReasonWhenTheDevicePollsThenTheDisplayRequestCarriesTheUpdateSource(WakeReason reason, string expected)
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
    [DisplayName("given the same filename when the device polls again then the image is not downloaded again")]
    public async Task GivenTheSameFilenameWhenTheDevicePollsAgainThenTheImageIsNotDownloadedAgain()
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
    [DisplayName("given a new filename when the device polls then the new image is downloaded")]
    public async Task GivenANewFilenameWhenTheDevicePollsThenTheNewImageIsDownloaded()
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
    [DisplayName("given a two bit png when it is downloaded then the image is described")]
    public async Task GivenATwoBitPngWhenItIsDownloadedThenTheImageIsDescribed()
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
    [DisplayName("given a refresh rate when the device polls then it sleeps for that many seconds")]
    public async Task GivenARefreshRateWhenTheDevicePollsThenItSleepsForThatManySeconds()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Display = () => StubServer.DisplayReply(StubServer.ContentFilename, 600);

        var sleep = await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(600));
        await Assert.That(scenario.State.Current.Screen.RefreshRateSeconds).IsEqualTo(600);
    }

    [Test]
    [DisplayName("given a speed factor when the device polls then the sleep is shortened")]
    public async Task GivenASpeedFactorWhenTheDevicePollsThenTheSleepIsShortened()
    {
        await using var scenario = new SimulatorScenario(SimulatorScenario.Registered(speedFactor: 10));
        scenario.Server.Display = () => StubServer.DisplayReply(StubServer.ContentFilename, 600);

        var sleep = await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(60));
    }

    [Test]
    [DisplayName("given a failed image download when the device polls then it sends an error log")]
    public async Task GivenAFailedImageDownloadWhenTheDevicePollsThenItSendsAnErrorLog()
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
    [DisplayName("given an image larger than the device accepts when it is downloaded then it is rejected")]
    public async Task GivenAnImageLargerThanTheDeviceAcceptsWhenItIsDownloadedThenItIsRejected()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Image = () => StubServer.PngReply(TestImages.Oversized());

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(scenario.State.Current.Screen.ImageVersion).IsEqualTo(0);
        await Assert.That(scenario.Server.RequestsTo("/api/log").Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given an unauthorized display when the device polls then it keeps the key and sends no log")]
    public async Task GivenAnUnauthorizedDisplayWhenTheDevicePollsThenItKeepsTheKeyAndSendsNoLog()
    {
        await using var scenario = new SimulatorScenario();
        scenario.Server.Display = () => StubServer.Status(HttpStatusCode.Unauthorized);

        await scenario.Cycle.RunAsync(WakeReason.Timer, CancellationToken.None);

        await Assert.That(scenario.State.Current.Registration.ApiKey).IsEqualTo(StubServer.ApiKey);
        await Assert.That(scenario.Server.RequestsTo("/api/log").Count).IsEqualTo(0);
        await Assert.That(scenario.State.Current.LastError).IsNotNull();
    }

    [Test]
    [DisplayName("given reset firmware when the device polls then it forgets the registration")]
    public async Task GivenResetFirmwareWhenTheDevicePollsThenItForgetsTheRegistration()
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
