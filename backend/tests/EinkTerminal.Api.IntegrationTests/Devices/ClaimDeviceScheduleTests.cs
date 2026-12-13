using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Testing;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Api.IntegrationTests.Devices;

public sealed class ClaimDeviceScheduleTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task Given_a_pending_device_when_claimed_then_an_empty_schedule_is_attached()
    {
        await using var scenario = await Scenario.CreateAsync();

        var result = await scenario.ClaimAsync();

        var schedules = await scenario.SchedulesAsync();
        var stored = await scenario.StoredDeviceAsync();
        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(schedules.Count).IsEqualTo(1);
        await Assert.That(schedules[0].DeviceId).IsEqualTo(scenario.Device.Id);
        await Assert.That(schedules[0].Days.Count).IsEqualTo(0);
        await Assert.That(stored.ScheduleId).IsEqualTo(schedules[0].Id);
    }

    [Test]
    public async Task Given_a_pending_device_with_a_schedule_when_claimed_then_no_second_schedule_is_created()
    {
        await using var scenario = await Scenario.CreateAsync();
        var existing = Schedule.Create(scenario.Device.Id);
        await scenario.Database.PersistAsync(existing);

        var result = await scenario.ClaimAsync();

        var schedules = await scenario.SchedulesAsync();
        var stored = await scenario.StoredDeviceAsync();
        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(schedules.Count).IsEqualTo(1);
        await Assert.That(stored.ScheduleId).IsEqualTo(existing.Id);
    }

    [Test]
    public async Task Given_a_claimed_device_when_claimed_again_then_it_fails_and_creates_no_second_schedule()
    {
        await using var scenario = await Scenario.CreateAsync();
        await scenario.ClaimAsync();

        var result = await scenario.ClaimAsync();

        var schedules = await scenario.SchedulesAsync();
        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(schedules.Count).IsEqualTo(1);
    }

    [Test]
    public async Task Given_an_invalid_name_when_claimed_then_it_fails_and_creates_no_schedule()
    {
        await using var scenario = await Scenario.CreateAsync();

        var result = await scenario.ClaimAsync(new string('x', 500));

        var schedules = await scenario.SchedulesAsync();
        var stored = await scenario.StoredDeviceAsync();
        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(schedules.Count).IsEqualTo(0);
        await Assert.That(stored.ScheduleId).IsNull();
    }

    [Test]
    public async Task Given_an_unknown_device_when_claimed_then_it_is_not_found_and_creates_no_schedule()
    {
        await using var scenario = await Scenario.CreateAsync();

        var result = await scenario.ClaimAsync(id: Guid.NewGuid());

        var schedules = await scenario.SchedulesAsync();
        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(schedules.Count).IsEqualTo(0);
    }

    private sealed class Scenario : IAsyncDisposable
    {
        private Scenario(TestDatabase database, Device device)
        {
            Database = database;
            Device = device;
        }

        public TestDatabase Database { get; }

        public Device Device { get; }

        public static async Task<Scenario> CreateAsync()
        {
            var postgres = await SharedTestContainers.Postgres.Value;
            var database = await TestDatabase.CreateAsync(postgres.GetConnectionString());
            var device = Device.Provision("AA:BB:CC:DD:EE:01", "og", "token", "ABC123", Now).Value;
            await database.PersistAsync(device);
            return new Scenario(database, device);
        }

        public async Task<Result<Device>> ClaimAsync(string name = "Kitchen", Guid? id = null)
        {
            await using var context = Database.CreateContext();
            var handler = new ManageDevices(context, new FakeDeviceDisplayResolver());
            return await handler.ClaimAsync(id ?? Device.Id.Value, name, CancellationToken.None);
        }

        public Task<List<Schedule>> SchedulesAsync() =>
            Database.QueryAsync(context => context.Schedules.AsNoTracking().ToListAsync());

        public Task<Device> StoredDeviceAsync() =>
            Database.QueryAsync(context => context.Devices.AsNoTracking().SingleAsync(device => device.Id == Device.Id));

        public async ValueTask DisposeAsync() => await Database.DropAsync();
    }
}
