using System.Text.Json;
using EinkTerminal.Application.Features.Scheduling;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Api.Contracts.Scheduling;

public static class SchedulingMappers
{
    public static ScheduleResponse ToResponse(this Schedule schedule) => new(
        schedule.Id.Value,
        schedule.DeviceId.Value,
        schedule.Days
            .OrderBy(day => day.Weekday)
            .Select(day => new ScheduleDayResponse(day.Weekday, day.DayPlanId.Value))
            .ToList());

    public static DayPlanSummaryResponse ToResponse(this DayPlanSummary summary) =>
        new(summary.Id.Value, summary.Name, summary.UsedOn);

    public static DayPlanResponse ToResponse(this DayPlan plan) => new(
        plan.Id.Value,
        plan.Name,
        plan.Blocks
            .OrderBy(block => block.Order)
            .Select(ToResponse)
            .ToList());

    public static IReadOnlyList<ScheduleDayAssignment> ToAssignments(this SetScheduleDaysRequest request) =>
        request.Days
            .Select(day => new ScheduleDayAssignment(day.Weekday, new DayPlanId(day.DayPlanId)))
            .ToList();

    public static IReadOnlyList<SlideViewDefinition> ToDefinitions(this SlideRequest request) =>
        request.Views
            .Select(view => new SlideViewDefinition(view.Position, new ViewId(view.ViewId), ToDocument(view.Settings)))
            .ToList();

    private static BlockResponse ToResponse(Block block) => new(
        block.Id.Value,
        block.Start,
        block.End,
        block.IntervalSeconds,
        block.Order,
        block.Rotation,
        block.Slides
            .OrderBy(slide => slide.Order)
            .Select(ToResponse)
            .ToList());

    private static SlideResponse ToResponse(Slide slide) => new(
        slide.Id.Value,
        slide.Order,
        slide.Layout,
        slide.Views
            .Select(view => new SlideViewResponse(view.Id.Value, view.Position, view.ViewId.Value, ToElement(view.Settings)))
            .ToList());

    private static JsonElement? ToElement(JsonDocument? settings) => settings?.RootElement.Clone();

    private static JsonDocument? ToDocument(JsonElement? settings) =>
        settings is { } element ? JsonDocument.Parse(element.GetRawText()) : null;
}
