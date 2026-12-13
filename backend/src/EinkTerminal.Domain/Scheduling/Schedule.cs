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
        if (assignments.Distinct().Count() != assignments.Count)
        {
            return SchedulingErrors.DuplicateAssignment();
        }

        _days.Clear();
        foreach (var assignment in assignments)
        {
            _days.Add(ScheduleDay.Create(assignment.Weekday, assignment.DayPlanId));
        }

        return Result.Success();
    }

    public IReadOnlyList<DayPlanId> DayPlansFor(DayOfWeek weekday) =>
        _days.Where(day => day.Weekday == weekday).Select(day => day.DayPlanId).ToList();

    public IReadOnlyList<DayOfWeek> WeekdaysOf(DayPlanId dayPlanId) =>
        _days.Where(day => day.DayPlanId == dayPlanId).Select(day => day.Weekday).ToList();
}
