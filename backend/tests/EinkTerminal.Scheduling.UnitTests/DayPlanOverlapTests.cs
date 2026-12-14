using EinkTerminal.Domain.Scheduling;
using static EinkTerminal.Scheduling.UnitTests.SchedulingTestData;

namespace EinkTerminal.Scheduling.UnitTests;

public sealed class DayPlanOverlapTests
{
    [Test]
    [DisplayName("given plans with separate hours when checked then they do not overlap")]
    public async Task GivenPlansWithSeparateHoursWhenCheckedThenTheyDoNotOverlap()
    {
        var morning = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(12, 0), 3600, Rotation.Sequence, 0);
        var evening = PlanWithSlides(new TimeOnly(12, 0), TimeOnly.MinValue, 3600, Rotation.Sequence, 0);

        var overlap = DayPlanOverlap.Overlap(morning, evening);

        await Assert.That(overlap).IsFalse();
    }

    [Test]
    [DisplayName("given plans sharing an hour when checked then they overlap")]
    public async Task GivenPlansSharingAnHourWhenCheckedThenTheyOverlap()
    {
        var morning = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(12, 0), 3600, Rotation.Sequence, 0);
        var midday = PlanWithSlides(new TimeOnly(11, 0), new TimeOnly(14, 0), 3600, Rotation.Sequence, 0);

        var overlap = DayPlanOverlap.Overlap(morning, midday);

        await Assert.That(overlap).IsTrue();
    }

    [Test]
    [DisplayName("given overlapping plans on different days when checking assignments then there is no conflict")]
    public async Task GivenOverlappingPlansOnDifferentDaysWhenCheckingAssignmentsThenThereIsNoConflict()
    {
        var first = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(12, 0), 3600, Rotation.Sequence, 0);
        var second = PlanWithSlides(new TimeOnly(8, 0), new TimeOnly(9, 0), 3600, Rotation.Sequence, 0);
        var plans = new Dictionary<DayPlanId, DayPlan> { [first.Id] = first, [second.Id] = second };

        var conflict = DayPlanOverlap.HasConflict(
            [new ScheduleDayAssignment(DayOfWeek.Monday, first.Id), new ScheduleDayAssignment(DayOfWeek.Tuesday, second.Id)],
            plans);

        await Assert.That(conflict).IsFalse();
    }

    [Test]
    [DisplayName("given overlapping plans on the same day when checking assignments then there is a conflict")]
    public async Task GivenOverlappingPlansOnTheSameDayWhenCheckingAssignmentsThenThereIsAConflict()
    {
        var first = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(12, 0), 3600, Rotation.Sequence, 0);
        var second = PlanWithSlides(new TimeOnly(8, 0), new TimeOnly(9, 0), 3600, Rotation.Sequence, 0);
        var plans = new Dictionary<DayPlanId, DayPlan> { [first.Id] = first, [second.Id] = second };

        var conflict = DayPlanOverlap.HasConflict(
            [new ScheduleDayAssignment(DayOfWeek.Monday, first.Id), new ScheduleDayAssignment(DayOfWeek.Monday, second.Id)],
            plans);

        await Assert.That(conflict).IsTrue();
    }
}
