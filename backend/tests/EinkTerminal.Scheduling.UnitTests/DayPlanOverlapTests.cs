using EinkTerminal.Domain.Scheduling;
using static EinkTerminal.Scheduling.UnitTests.SchedulingTestData;

namespace EinkTerminal.Scheduling.UnitTests;

public sealed class DayPlanOverlapTests
{
    [Test]
    public async Task given_plans_with_separate_hours_when_checked_then_they_do_not_overlap()
    {
        var morning = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(12, 0), 3600, Rotation.Sequence, 0);
        var evening = PlanWithSlides(new TimeOnly(12, 0), TimeOnly.MinValue, 3600, Rotation.Sequence, 0);

        var overlap = DayPlanOverlap.Overlap(morning, evening);

        await Assert.That(overlap).IsFalse();
    }

    [Test]
    public async Task given_plans_sharing_an_hour_when_checked_then_they_overlap()
    {
        var morning = PlanWithSlides(new TimeOnly(7, 0), new TimeOnly(12, 0), 3600, Rotation.Sequence, 0);
        var midday = PlanWithSlides(new TimeOnly(11, 0), new TimeOnly(14, 0), 3600, Rotation.Sequence, 0);

        var overlap = DayPlanOverlap.Overlap(morning, midday);

        await Assert.That(overlap).IsTrue();
    }

    [Test]
    public async Task given_overlapping_plans_on_different_days_when_checking_assignments_then_there_is_no_conflict()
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
    public async Task given_overlapping_plans_on_the_same_day_when_checking_assignments_then_there_is_a_conflict()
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
