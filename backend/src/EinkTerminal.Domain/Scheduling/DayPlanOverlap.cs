namespace EinkTerminal.Domain.Scheduling;

public static class DayPlanOverlap
{
    public static bool Overlap(DayPlan first, DayPlan second) =>
        first.Blocks.Any(block => second.Blocks.Any(other => other.Overlaps(block.Start, block.End)));

    public static bool HasConflict(
        IReadOnlyList<ScheduleDayAssignment> assignments,
        IReadOnlyDictionary<DayPlanId, DayPlan> plans)
    {
        foreach (var weekday in assignments.Select(assignment => assignment.Weekday).Distinct())
        {
            var onDay = assignments
                .Where(assignment => assignment.Weekday == weekday)
                .Select(assignment => plans.GetValueOrDefault(assignment.DayPlanId))
                .OfType<DayPlan>()
                .ToList();

            if (AnyPairOverlaps(onDay))
            {
                return true;
            }
        }

        return false;
    }

    private static bool AnyPairOverlaps(IReadOnlyList<DayPlan> plans)
    {
        for (var i = 0; i < plans.Count; i++)
        {
            for (var j = i + 1; j < plans.Count; j++)
            {
                if (Overlap(plans[i], plans[j]))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
