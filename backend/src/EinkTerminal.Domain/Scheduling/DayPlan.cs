using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Scheduling;

public sealed class DayPlan : AggregateRoot<DayPlanId>
{
    private readonly List<Block> _blocks = [];

    private DayPlan()
    {
    }

    public ScheduleId ScheduleId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public IReadOnlyList<Block> Blocks => _blocks;
}
