using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Persistence;
using EinkTerminal.DeviceSimulator.Tests.Support;

namespace EinkTerminal.DeviceSimulator.Tests.Persistence;

public sealed class JsonStateStoreTests
{
    [Test]
    public async Task given_a_saved_state_when_loading_then_registration_settings_and_screen_are_restored()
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
    public async Task given_no_state_file_when_loading_then_nothing_is_returned()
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
    public async Task given_a_corrupt_state_file_when_loading_then_nothing_is_returned()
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
    public async Task given_a_stored_registration_when_the_simulator_restarts_then_the_holder_keeps_the_api_key()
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
