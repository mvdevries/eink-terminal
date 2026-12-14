using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Platform;

public sealed class SettingsTimeZoneTests
{
    private const string Amsterdam = "Europe/Amsterdam";
    private static readonly DateTimeOffset MondayMidnightUtc = new(2026, 12, 14, 0, 0, 0, TimeSpan.Zero);

    [Test]
    [DisplayName("given a block at seven local time when it is half past six utc then the slide is active")]
    public async Task GivenABlockAtSevenLocalTimeWhenItIsHalfPastSixUtcThenTheSlideIsActive()
    {
        var (schedule, plans) = MorningBlockOnMonday();
        var localNow = SettingsTimeZone.ToLocal(MondayMidnightUtc.AddHours(6).AddMinutes(30), Amsterdam);

        var resolution = Scheduler.Resolve(schedule, plans, localNow, SchedulerSettings.Default);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Slide);
    }

    [Test]
    [DisplayName("given a block at seven local time when it is half past five utc then the device sleeps until six utc in local time")]
    public async Task GivenABlockAtSevenLocalTimeWhenItIsHalfPastFiveUtcThenTheDeviceSleepsUntilSixUtcInLocalTime()
    {
        var (schedule, plans) = MorningBlockOnMonday();
        var localNow = SettingsTimeZone.ToLocal(MondayMidnightUtc.AddHours(5).AddMinutes(30), Amsterdam);

        var resolution = Scheduler.Resolve(schedule, plans, localNow, SchedulerSettings.Default);

        await Assert.That(resolution.Outcome).IsEqualTo(ScheduleOutcome.Sleeping);
        await Assert.That(resolution.SleepUntil).IsEqualTo(MondayMidnightUtc.AddHours(6));
        await Assert.That(resolution.SleepUntil!.Value.Offset).IsEqualTo(TimeSpan.FromHours(1));
    }

    private static (Schedule Schedule, IReadOnlyDictionary<DayPlanId, DayPlan> Plans) MorningBlockOnMonday()
    {
        var schedule = Schedule.Create(DeviceId.New());
        var plan = DayPlan.Create(schedule.Id, "Morning").Value;
        var block = plan.AddBlock(new TimeOnly(7, 0), new TimeOnly(8, 0), 3600, Rotation.Sequence).Value;
        plan.AddSlide(block.Id, Layout.Full, [new SlideViewDefinition(ViewPosition.Full, ViewId.New(), null)]);
        schedule.SetDays([new ScheduleDayAssignment(DayOfWeek.Monday, plan.Id)]);
        return (schedule, new Dictionary<DayPlanId, DayPlan> { [plan.Id] = plan });
    }
}
