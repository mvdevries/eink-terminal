using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Scheduling.UnitTests;

public sealed class ScheduleBehaviorTests
{
    [Test]
    [DisplayName("given distinct weekdays when setting days then each weekday maps to its plan")]
    public async Task GivenDistinctWeekdaysWhenSettingDaysThenEachWeekdayMapsToItsPlan()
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
    [DisplayName("given two plans on one weekday when setting days then both are assigned")]
    public async Task GivenTwoPlansOnOneWeekdayWhenSettingDaysThenBothAreAssigned()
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
    [DisplayName("given the same plan twice on one weekday when setting days then it fails")]
    public async Task GivenTheSamePlanTwiceOnOneWeekdayWhenSettingDaysThenItFails()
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
    [DisplayName("given days already set when setting days again then the days are replaced")]
    public async Task GivenDaysAlreadySetWhenSettingDaysAgainThenTheDaysAreReplaced()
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
