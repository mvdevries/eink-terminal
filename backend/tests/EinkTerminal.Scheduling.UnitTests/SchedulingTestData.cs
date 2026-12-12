using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Scheduling.UnitTests;

internal static class SchedulingTestData
{
    public static readonly ScheduleId SampleScheduleId = ScheduleId.New();

    public static SlideViewDefinition FullView() => new(ViewPosition.Full, ViewId.New(), null);

    public static SlideViewDefinition LeftView() => new(ViewPosition.Left, ViewId.New(), null);

    public static SlideViewDefinition RightView() => new(ViewPosition.Right, ViewId.New(), null);

    public static DayPlan PlanWithSlides(
        TimeOnly start,
        TimeOnly end,
        int intervalSeconds,
        Rotation rotation,
        int slideCount,
        string name = "Sample plan")
    {
        var plan = DayPlan.Create(SampleScheduleId, name).Value;
        var block = plan.AddBlock(start, end, intervalSeconds, rotation).Value;
        for (var index = 0; index < slideCount; index++)
        {
            plan.AddSlide(block.Id, Layout.Full, [FullView()]);
        }

        return plan;
    }

    public static (Schedule Schedule, IReadOnlyDictionary<DayPlanId, DayPlan> Plans) SingleDay(DayOfWeek weekday, DayPlan plan)
    {
        var schedule = Schedule.Create(DeviceId.New());
        schedule.SetDays([new ScheduleDayAssignment(weekday, plan.Id)]);
        return (schedule, new Dictionary<DayPlanId, DayPlan> { [plan.Id] = plan });
    }

    public static (Schedule Schedule, IReadOnlyDictionary<DayPlanId, DayPlan> Plans) Week(
        IReadOnlyList<(DayOfWeek Weekday, DayPlan Plan)> days)
    {
        var schedule = Schedule.Create(DeviceId.New());
        schedule.SetDays(days.Select(day => new ScheduleDayAssignment(day.Weekday, day.Plan.Id)).ToList());
        var plans = days.ToDictionary(day => day.Plan.Id, day => day.Plan);
        return (schedule, plans);
    }

    public static DateTimeOffset On(DayOfWeek weekday, int hour, int minute = 0, int second = 0)
    {
        var anchor = new DateTimeOffset(2026, 12, 14, 0, 0, 0, TimeSpan.Zero);
        var delta = ((int)weekday - (int)anchor.DayOfWeek + 7) % 7;
        return anchor.AddDays(delta).AddHours(hour).AddMinutes(minute).AddSeconds(second);
    }
}
