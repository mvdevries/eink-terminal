using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Domain.Scheduling;

public sealed class Schedule : AggregateRoot<ScheduleId>
{
    private readonly List<ScheduleDay> _days = [];

    private Schedule()
    {
    }

    public DeviceId DeviceId { get; private set; }

    public IReadOnlyList<ScheduleDay> Days => _days;
}
