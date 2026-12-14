using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Testing;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Api.IntegrationTests.Devices;

[ClassDataSource<SharedDatabase>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(ClaimDeviceScheduleTests))]
public sealed class ClaimDeviceScheduleTests(SharedDatabase shared)
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    private Device _device = null!;

    private TestDatabase Database => shared.Database;

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public async Task ResetAndSeedAsync()
    {
        await Database.ResetAsync();
        _device = Device.Provision("AA:BB:CC:DD:EE:01", "og", "token", "ABC123", Now).Value;
        await Database.PersistAsync(_device);
    }

    [Test]
    [DisplayName("given a pending device when claimed then an empty schedule is attached")]
    public async Task GivenAPendingDeviceWhenClaimedThenAnEmptyScheduleIsAttached()
    {
        var result = await ClaimAsync();

        var schedules = await SchedulesAsync();
        var stored = await StoredDeviceAsync();
        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(schedules.Count).IsEqualTo(1);
        await Assert.That(schedules[0].DeviceId).IsEqualTo(_device.Id);
        await Assert.That(schedules[0].Days.Count).IsEqualTo(0);
        await Assert.That(stored.ScheduleId).IsEqualTo(schedules[0].Id);
    }

    [Test]
    [DisplayName("given a pending device with a schedule when claimed then no second schedule is created")]
    public async Task GivenAPendingDeviceWithAScheduleWhenClaimedThenNoSecondScheduleIsCreated()
    {
        var existing = Schedule.Create(_device.Id);
        await Database.PersistAsync(existing);

        var result = await ClaimAsync();

        var schedules = await SchedulesAsync();
        var stored = await StoredDeviceAsync();
        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(schedules.Count).IsEqualTo(1);
        await Assert.That(stored.ScheduleId).IsEqualTo(existing.Id);
    }

    [Test]
    [DisplayName("given an invalid name when claimed then it fails and creates no schedule")]
    public async Task GivenAnInvalidNameWhenClaimedThenItFailsAndCreatesNoSchedule()
    {
        var result = await ClaimAsync(new string('x', 500));

        var schedules = await SchedulesAsync();
        var stored = await StoredDeviceAsync();
        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(schedules.Count).IsEqualTo(0);
        await Assert.That(stored.ScheduleId).IsNull();
    }

    [Test]
    [DisplayName("given an unknown device when claimed then it is not found and creates no schedule")]
    public async Task GivenAnUnknownDeviceWhenClaimedThenItIsNotFoundAndCreatesNoSchedule()
    {
        var result = await ClaimAsync(id: Guid.NewGuid());

        var schedules = await SchedulesAsync();
        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(schedules.Count).IsEqualTo(0);
    }

    private async Task<Result<Device>> ClaimAsync(string name = "Kitchen", Guid? id = null)
    {
        await using var context = Database.CreateContext();
        var handler = new ManageDevices(context, new FakeDeviceDisplayResolver());
        return await handler.ClaimAsync(id ?? _device.Id.Value, name, CancellationToken.None);
    }

    private Task<List<Schedule>> SchedulesAsync() =>
        Database.QueryAsync(context => context.Schedules.AsNoTracking().ToListAsync());

    private Task<Device> StoredDeviceAsync() =>
        Database.QueryAsync(context => context.Devices.AsNoTracking().SingleAsync(device => device.Id == _device.Id));
}
