using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Domain.Scheduling;

public sealed record ScheduleDayAssignment(DayOfWeek Weekday, DayPlanId DayPlanId);

public sealed class Schedule : AggregateRoot<ScheduleId>
{
    private readonly List<ScheduleDay> _days = [];

    private Schedule()
    {
    }

    public DeviceId DeviceId { get; private set; }

    public IReadOnlyList<ScheduleDay> Days => _days;

    public static Schedule Create(DeviceId deviceId) =>
        new() { Id = ScheduleId.New(), DeviceId = deviceId };

    public Result SetDays(IReadOnlyList<ScheduleDayAssignment> assignments)
    {
        if (assignments.Select(assignment => assignment.Weekday).Distinct().Count() != assignments.Count)
        {
            return SchedulingErrors.DuplicateWeekday();
        }

        _days.Clear();
        foreach (var assignment in assignments)
        {
            _days.Add(ScheduleDay.Create(assignment.Weekday, assignment.DayPlanId));
        }

        return Result.Success();
    }

    public DayPlanId? DayPlanFor(DayOfWeek weekday) =>
        _days.SingleOrDefault(day => day.Weekday == weekday)?.DayPlanId;
}
