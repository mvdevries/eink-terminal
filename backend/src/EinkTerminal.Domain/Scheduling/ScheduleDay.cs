using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Scheduling;

public sealed class ScheduleDay : Entity<ScheduleDayId>
{
    private ScheduleDay()
    {
    }

    public DayOfWeek Weekday { get; private set; }

    public DayPlanId DayPlanId { get; private set; }
}
