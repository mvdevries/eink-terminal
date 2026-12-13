using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Devices;

public static class QuickCycleErrors
{
    public static Error TooManyViews() =>
        Error.Invalid("quick_cycle.too_many_views", $"A quick cycle can have at most {QuickCycle.MaxViews} views.");

    public static Error DuplicateViews() =>
        Error.Invalid("quick_cycle.duplicate_views", "A view may appear in the quick cycle only once.");

    public static Error TimeoutOutOfRange() =>
        Error.Invalid(
            "quick_cycle.timeout_out_of_range",
            $"The quick cycle timeout must be between {QuickCycle.MinTimeoutSeconds} and {QuickCycle.MaxTimeoutSeconds} seconds.");

    public static Error ViewNotFound() =>
        Error.Invalid("quick_cycle.view_not_found", "A view in the quick cycle does not exist.");
}
