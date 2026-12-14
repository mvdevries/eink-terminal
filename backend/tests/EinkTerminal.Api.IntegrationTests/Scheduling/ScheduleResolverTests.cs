using EinkTerminal.Api.IntegrationTests.QuickCycles;
using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Application.Features.Scheduling;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Api.IntegrationTests.Scheduling;

[ClassDataSource<QuickCycleApi>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(ScheduleResolverTests))]
public sealed class ScheduleResolverTests(QuickCycleApi api)
{
    private static readonly DateTimeOffset MondayMidnightUtc = new(2026, 12, 14, 0, 0, 0, TimeSpan.Zero);

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public Task ResetAsync() => api.ResetAsync();

    [Test]
    [DisplayName("given a block at seven in the stored time zone when it is half past five utc then the device sleeps until six utc with the next app name")]
    public async Task GivenABlockAtSevenInTheStoredTimeZoneWhenItIsHalfPastFiveUtcThenTheDeviceSleepsUntilSixUtcWithTheNextAppName()
    {
        var deviceId = await SeedMorningBlockAsync();

        var resolution = await ResolveAsync(deviceId, MondayMidnightUtc.AddHours(5).AddMinutes(30));

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.SleepUntil).IsEqualTo(MondayMidnightUtc.AddHours(6));
        await Assert.That(resolution.SleepUntil!.Value.Offset).IsEqualTo(TimeSpan.FromHours(1));
        await Assert.That(resolution.NextSlideName).IsEqualTo("cycle-1");
    }

    private async Task<DeviceId> SeedMorningBlockAsync()
    {
        var apps = await api.AddAppsAsync(1);
        var device = await api.AddDeviceAsync(claimed: true, cycleEnabled: false, cycleApps: []);
        var schedule = Schedule.Create(device.Id);
        var plan = DayPlan.Create(schedule.Id, "Morning").Value;
        var block = plan.AddBlock(new TimeOnly(7, 0), new TimeOnly(8, 0), 3600, Rotation.Sequence).Value;
        plan.AddSlide(block.Id, Layout.Full, [new SlideViewDefinition(ViewPosition.Full, apps[0].Views[0].Id, null)]);
        schedule.SetDays([new ScheduleDayAssignment(DayOfWeek.Monday, plan.Id)]);
        await api.Database.PersistAsync(schedule, plan);
        await UseTimeZoneAsync("Europe/Amsterdam");
        return device.Id;
    }

    private async Task UseTimeZoneAsync(string timeZone)
    {
        await using var scope = api.Services.CreateAsyncScope();
        var settings = scope.ServiceProvider.GetRequiredService<ManageSystemSettings>();
        var update = new SystemSettingsUpdate(60, 3600, 1, timeZone, null, null);
        await settings.UpdateAsync(update, CancellationToken.None);
    }

    private async Task<ScheduleResolution> ResolveAsync(DeviceId deviceId, DateTimeOffset now)
    {
        await using var scope = api.Services.CreateAsyncScope();
        var resolver = scope.ServiceProvider.GetRequiredService<ScheduleResolver>();
        return await resolver.ResolveForDeviceAsync(deviceId, now, CancellationToken.None);
    }
}
