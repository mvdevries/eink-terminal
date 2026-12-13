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
        await Assert.That(schedule.DayPlansFor(DayOfWeek.Monday)).IsEquivalentTo([workday]);
        await Assert.That(schedule.DayPlansFor(DayOfWeek.Saturday)).IsEquivalentTo([weekend]);
        await Assert.That(schedule.DayPlansFor(DayOfWeek.Sunday).Count).IsEqualTo(0);
    }

    [Test]
    public async Task given_two_plans_on_one_weekday_when_setting_days_then_both_are_assigned()
    {
        var schedule = Schedule.Create(DeviceId.New());
        var morning = DayPlanId.New();
        var evening = DayPlanId.New();

        var result = schedule.SetDays(
        [
            new ScheduleDayAssignment(DayOfWeek.Monday, morning),
            new ScheduleDayAssignment(DayOfWeek.Monday, evening),
        ]);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(schedule.DayPlansFor(DayOfWeek.Monday)).IsEquivalentTo([morning, evening]);
    }

    [Test]
    public async Task given_the_same_plan_twice_on_one_weekday_when_setting_days_then_it_fails()
    {
        var schedule = Schedule.Create(DeviceId.New());
        var plan = DayPlanId.New();

        var result = schedule.SetDays(
        [
            new ScheduleDayAssignment(DayOfWeek.Monday, plan),
            new ScheduleDayAssignment(DayOfWeek.Monday, plan),
        ]);

        await Assert.That(result.Error.Code).IsEqualTo("schedule.duplicate_assignment");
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
        await Assert.That(schedule.DayPlansFor(DayOfWeek.Monday).Count).IsEqualTo(0);
        await Assert.That(schedule.DayPlansFor(DayOfWeek.Tuesday)).IsEquivalentTo([second]);
    }
}
