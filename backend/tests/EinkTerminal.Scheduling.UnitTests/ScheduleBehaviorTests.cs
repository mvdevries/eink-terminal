using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Scheduling.UnitTests;

public sealed class ScheduleBehaviorTests
{
    [Test]
    public async Task given_distinct_weekdays_when_setting_days_then_each_weekday_maps_to_its_plan()
    {
        var schedule = Schedule.Create(DeviceId.New());
        var workday = DayPlanId.New();
        var weekend = DayPlanId.New();

        var result = schedule.SetDays(
        [
            new ScheduleDayAssignment(DayOfWeek.Monday, workday),
            new ScheduleDayAssignment(DayOfWeek.Saturday, weekend),
        ]);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(schedule.DayPlanFor(DayOfWeek.Monday)!.Value).IsEqualTo(workday);
        await Assert.That(schedule.DayPlanFor(DayOfWeek.Saturday)!.Value).IsEqualTo(weekend);
        await Assert.That(schedule.DayPlanFor(DayOfWeek.Sunday).HasValue).IsFalse();
    }

    [Test]
    public async Task given_a_repeated_weekday_when_setting_days_then_it_fails()
    {
        var schedule = Schedule.Create(DeviceId.New());

        var result = schedule.SetDays(
        [
            new ScheduleDayAssignment(DayOfWeek.Monday, DayPlanId.New()),
            new ScheduleDayAssignment(DayOfWeek.Monday, DayPlanId.New()),
        ]);

        await Assert.That(result.Error.Code).IsEqualTo("schedule.duplicate_weekday");
    }

    [Test]
    public async Task given_days_already_set_when_setting_days_again_then_the_days_are_replaced()
    {
        var schedule = Schedule.Create(DeviceId.New());
        var first = DayPlanId.New();
        var second = DayPlanId.New();
        schedule.SetDays([new ScheduleDayAssignment(DayOfWeek.Monday, first)]);

        schedule.SetDays([new ScheduleDayAssignment(DayOfWeek.Tuesday, second)]);

        await Assert.That(schedule.Days.Count).IsEqualTo(1);
        await Assert.That(schedule.DayPlanFor(DayOfWeek.Monday).HasValue).IsFalse();
        await Assert.That(schedule.DayPlanFor(DayOfWeek.Tuesday)!.Value).IsEqualTo(second);
    }
}
