using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Application.Features.QuickCycles;

public sealed record QuickCycleSettings(bool Enabled, IReadOnlyList<Guid> ViewIds, int TimeoutSeconds)
{
    public static QuickCycleSettings Default { get; } = new(false, [], QuickCycle.DefaultTimeoutSeconds);

    public static QuickCycleSettings From(QuickCycle cycle) =>
        new(cycle.Enabled, cycle.OrderedViewIds().Select(viewId => viewId.Value).ToList(), cycle.TimeoutSeconds);

    public IReadOnlyList<ViewId> TypedViewIds() => ViewIds.Select(value => new ViewId(value)).ToList();
}
