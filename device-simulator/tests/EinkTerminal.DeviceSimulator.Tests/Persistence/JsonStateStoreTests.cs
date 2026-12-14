using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Persistence;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Persistence;

public sealed class JsonStateStoreTests
{
    [Test]
    [DisplayName("given a saved state when loading then registration settings and screen are restored")]
    public async Task GivenASavedStateWhenLoadingThenRegistrationSettingsAndScreenAreRestored()
    {
        var directory = TestDirectory.Create();
        try
        {
            var store = new JsonStateStore(directory);
            var saved = SimulatorScenario.Registered(speedFactor: 5) with
            {
                Screen = new DeviceScreen { Filename = StubServer.ContentFilename, RefreshRateSeconds = 600, ImageVersion = 3 },
                LastWake = new WakeRecord(ManualTimeProvider.DefaultStart, WakeReason.Button, "EXT1"),
            };

            store.Save(saved);
            var loaded = new JsonStateStore(directory).Load()!;

            await Assert.That(loaded.Registration).IsEqualTo(saved.Registration);
            await Assert.That(loaded.Settings).IsEqualTo(saved.Settings);
            await Assert.That(loaded.Screen).IsEqualTo(saved.Screen);
            await Assert.That(loaded.LastWake).IsEqualTo(saved.LastWake);
        }
        finally
        {
            TestDirectory.Delete(directory);
        }
    }

    [Test]
    [DisplayName("given no state file when loading then nothing is returned")]
    public async Task GivenNoStateFileWhenLoadingThenNothingIsReturned()
    {
        var directory = TestDirectory.Create();
        try
        {
            var loaded = new JsonStateStore(directory).Load();

            await Assert.That(loaded).IsNull();
        }
        finally
        {
            TestDirectory.Delete(directory);
        }
    }

    [Test]
    [DisplayName("given a corrupt state file when loading then nothing is returned")]
    public async Task GivenACorruptStateFileWhenLoadingThenNothingIsReturned()
    {
        var directory = TestDirectory.Create();
        try
        {
            var store = new JsonStateStore(directory);
            await File.WriteAllTextAsync(store.FilePath, "{ not json");

            var loaded = store.Load();

            await Assert.That(loaded).IsNull();
        }
        finally
        {
            TestDirectory.Delete(directory);
        }
    }

    [Test]
    [DisplayName("given a stored registration when the simulator restarts then the holder keeps the api key")]
    public async Task GivenAStoredRegistrationWhenTheSimulatorRestartsThenTheHolderKeepsTheApiKey()
    {
        var directory = TestDirectory.Create();
        try
        {
            var store = new JsonStateStore(directory);
            new DeviceStateHolder(store, SimulatorScenario.Registered()).Update(state => state.Sleep(ManualTimeProvider.DefaultStart));

            var restarted = new DeviceStateHolder(new JsonStateStore(directory), SimulatorScenario.Unregistered());

            await Assert.That(restarted.Current.Registration.ApiKey).IsEqualTo(StubServer.ApiKey);
            await Assert.That(restarted.Current.Phase).IsEqualTo(DevicePhase.Booting);
        }
        finally
        {
            TestDirectory.Delete(directory);
        }
    }
}
