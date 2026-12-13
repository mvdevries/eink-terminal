using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Imaging;
using EinkTerminal.DeviceSimulator.Persistence;
using EinkTerminal.DeviceSimulator.Server;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.DeviceSimulator.Tests.Support;

public sealed class SimulatorScenario : IAsyncDisposable
{
    public static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(10);

    private DeviceLoop? _loop;

    public SimulatorScenario(DeviceState? initial = null)
    {
        DataDirectory = TestDirectory.Create();
        Server = new StubServer();
        Time = new ManualTimeProvider();
        Store = new JsonStateStore(DataDirectory);
        Images = new ImageStore(DataDirectory);
        State = new DeviceStateHolder(Store, initial ?? Registered());
        RequestLog = new RequestLog();
        Client = new TrmnlServerClient(new StubHttpClientFactory(Server), RequestLog, Time);
        Cycle = new DeviceCycle(State, Client, Images, Time);
        WakeSignal = new WakeSignal(Time);
    }

    public string DataDirectory { get; }

    public StubServer Server { get; }

    public ManualTimeProvider Time { get; }

    public JsonStateStore Store { get; }

    public ImageStore Images { get; }

    public DeviceStateHolder State { get; }

    public RequestLog RequestLog { get; }

    public TrmnlServerClient Client { get; }

    public DeviceCycle Cycle { get; }

    public WakeSignal WakeSignal { get; }

    public static DeviceState Unregistered(double speedFactor = 1) => new()
    {
        Settings = new DeviceSettings { ServerUrl = StubServer.ServerUrl, SpeedFactor = speedFactor },
    };

    public static DeviceState Registered(double speedFactor = 1) => Unregistered(speedFactor) with
    {
        Registration = new DeviceRegistration
        {
            Status = RegistrationStatus.Pending,
            ApiKey = StubServer.ApiKey,
            FriendlyId = StubServer.FriendlyId,
            SetupImageUrl = StubServer.ImageUrl(StubServer.PendingFilename),
        },
    };

    public async Task StartLoopAsync()
    {
        _loop = new DeviceLoop(Cycle, WakeSignal, State, Time, NullLogger<DeviceLoop>.Instance);
        await _loop.StartAsync(CancellationToken.None);
    }

    public Task WaitForDisplayCallsAsync(int count) =>
        WaitUntilAsync(() => Server.RequestsTo("/api/display").Count >= count);

    public Task WaitUntilAsleepAsync() =>
        WaitUntilAsync(() => State.Current.Phase == DevicePhase.Sleeping && Time.ActiveTimers > 0);

    public static async Task WaitUntilAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow + WaitTimeout;
        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException("The condition was not met in time.");
            }

            await Task.Delay(10);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_loop is not null)
        {
            await _loop.StopAsync(CancellationToken.None);
            _loop.Dispose();
        }

        Server.Dispose();
        TestDirectory.Delete(DataDirectory);
    }
}

public static class TestDirectory
{
    public static string Create()
    {
        var path = Path.Combine(Path.GetTempPath(), "eink-device-simulator-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    public static void Delete(string path)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }
}
