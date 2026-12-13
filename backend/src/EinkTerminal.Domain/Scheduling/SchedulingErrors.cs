using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Scheduling;

public static class SchedulingErrors
{
    public static Error EmptyDayPlanName() =>
        Error.Invalid("day_plan.empty_name", "A day plan must have a name.");

    public static Error DayPlanNotFound() =>
        Error.NotFound("day_plan.not_found", "The day plan was not found.");

    public static Error DayPlanInUse() =>
        Error.Conflict("day_plan.in_use", "The day plan is still linked to a weekday.");

    public static Error DuplicateAssignment() =>
        Error.Invalid("schedule.duplicate_assignment", "A day plan may be assigned to a weekday only once.");

    public static Error OverlappingDayPlans() =>
        Error.Invalid("schedule.overlapping_day_plans", "Day plans on the same weekday must not overlap in time.");

    public static Error BlockOverlapsOtherDayPlan() =>
        Error.Invalid("block.overlaps_other_day_plan", "The block overlaps a block of another day plan on the same weekday.");

    public static Error UnknownDayPlan() =>
        Error.Invalid("schedule.unknown_day_plan", "A weekday references a day plan that does not belong to this schedule.");

    public static Error BlockNotFound() =>
        Error.NotFound("block.not_found", "The block was not found.");

    public static Error InvalidTimeRange() =>
        Error.Invalid("block.invalid_time_range", "A block must end after it starts.");

    public static Error InvalidInterval() =>
        Error.Invalid("block.invalid_interval", "A block interval must be greater than zero.");

    public static Error OverlappingBlocks() =>
        Error.Invalid("block.overlaps", "Blocks within a day plan must not overlap.");

    public static Error SlideNotFound() =>
        Error.NotFound("slide.not_found", "The slide was not found.");

    public static Error InvalidFullLayout() =>
        Error.Invalid("slide.invalid_full_layout", "A full slide must have exactly one full view.");

    public static Error InvalidSplitLayout() =>
        Error.Invalid("slide.invalid_split_layout", "A split slide must have exactly one left and one right view.");

    public static Error IncompleteSlideOrder() =>
        Error.Invalid("slide.incomplete_order", "The slide order must list every slide in the block exactly once.");
}
