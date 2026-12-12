using EinkTerminal.Api.Contracts.Scheduling;
using EinkTerminal.Api.Extensions;
using EinkTerminal.Application.Features.Scheduling;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Api.Endpoints.Scheduling;

public sealed class SchedulingEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Scheduling");

        group.MapGet("devices/{deviceId:guid}/schedule", GetSchedule)
            .WithName("GetSchedule").Produces<ScheduleResponse>();
        group.MapPut("schedules/{id:guid}/days", SetScheduleDays)
            .WithName("SetScheduleDays").Produces<ScheduleResponse>();

        group.MapGet("schedules/{id:guid}/day-plans", GetDayPlans)
            .WithName("GetDayPlans").Produces<IReadOnlyList<DayPlanSummaryResponse>>();
        group.MapPost("schedules/{id:guid}/day-plans", CreateDayPlan)
            .WithName("CreateDayPlan").Produces<DayPlanResponse>();
        group.MapGet("day-plans/{id:guid}", GetDayPlan)
            .WithName("GetDayPlan").Produces<DayPlanResponse>();
        group.MapPut("day-plans/{id:guid}", RenameDayPlan)
            .WithName("RenameDayPlan").Produces<DayPlanResponse>();
        group.MapDelete("day-plans/{id:guid}", DeleteDayPlan)
            .WithName("DeleteDayPlan").Produces(StatusCodes.Status204NoContent);

        group.MapPost("day-plans/{id:guid}/blocks", AddBlock)
            .WithName("AddBlock").Produces<DayPlanResponse>();
        group.MapPut("day-plans/{id:guid}/blocks/{blockId:guid}", UpdateBlock)
            .WithName("UpdateBlock").Produces<DayPlanResponse>();
        group.MapDelete("day-plans/{id:guid}/blocks/{blockId:guid}", DeleteBlock)
            .WithName("DeleteBlock").Produces<DayPlanResponse>();

        group.MapPost("day-plans/{id:guid}/blocks/{blockId:guid}/slides", AddSlide)
            .WithName("AddSlide").Produces<DayPlanResponse>();
        group.MapPut("day-plans/{id:guid}/blocks/{blockId:guid}/slides/{slideId:guid}", UpdateSlide)
            .WithName("UpdateSlide").Produces<DayPlanResponse>();
        group.MapDelete("day-plans/{id:guid}/blocks/{blockId:guid}/slides/{slideId:guid}", DeleteSlide)
            .WithName("DeleteSlide").Produces<DayPlanResponse>();
        group.MapPut("day-plans/{id:guid}/blocks/{blockId:guid}/slides/order", ReorderSlides)
            .WithName("ReorderSlides").Produces<DayPlanResponse>();
    }

    private static async Task<IResult> GetSchedule(Guid deviceId, SchedulesHandler handler, CancellationToken cancellationToken) =>
        Match(await handler.GetByDeviceAsync(new DeviceId(deviceId), cancellationToken), schedule => schedule.ToResponse());

    private static async Task<IResult> SetScheduleDays(Guid id, SetScheduleDaysRequest request, SchedulesHandler handler, CancellationToken cancellationToken) =>
        Match(await handler.SetDaysAsync(new ScheduleId(id), request.ToAssignments(), cancellationToken), schedule => schedule.ToResponse());

    private static async Task<IResult> GetDayPlans(Guid id, DayPlansHandler handler, CancellationToken cancellationToken) =>
        Match(
            await handler.ListAsync(new ScheduleId(id), cancellationToken),
            summaries => summaries.Select(summary => summary.ToResponse()).ToList());

    private static async Task<IResult> CreateDayPlan(Guid id, CreateDayPlanRequest request, DayPlansHandler handler, CancellationToken cancellationToken) =>
        Match(await handler.CreateAsync(new ScheduleId(id), request.Name, cancellationToken), plan => plan.ToResponse());

    private static async Task<IResult> GetDayPlan(Guid id, DayPlansHandler handler, CancellationToken cancellationToken) =>
        Match(await handler.GetAsync(new DayPlanId(id), cancellationToken), plan => plan.ToResponse());

    private static async Task<IResult> RenameDayPlan(Guid id, RenameDayPlanRequest request, DayPlansHandler handler, CancellationToken cancellationToken) =>
        Match(await handler.RenameAsync(new DayPlanId(id), request.Name, cancellationToken), plan => plan.ToResponse());

    private static async Task<IResult> DeleteDayPlan(Guid id, DayPlansHandler handler, CancellationToken cancellationToken) =>
        Match(await handler.DeleteAsync(new DayPlanId(id), cancellationToken));

    private static async Task<IResult> AddBlock(Guid id, BlockRequest request, BlocksHandler handler, CancellationToken cancellationToken) =>
        Match(
            await handler.AddAsync(new DayPlanId(id), request.Start, request.End, request.IntervalSeconds, request.Rotation, cancellationToken),
            plan => plan.ToResponse());

    private static async Task<IResult> UpdateBlock(Guid id, Guid blockId, BlockRequest request, BlocksHandler handler, CancellationToken cancellationToken) =>
        Match(
            await handler.UpdateAsync(new DayPlanId(id), new BlockId(blockId), request.Start, request.End, request.IntervalSeconds, request.Rotation, cancellationToken),
            plan => plan.ToResponse());

    private static async Task<IResult> DeleteBlock(Guid id, Guid blockId, BlocksHandler handler, CancellationToken cancellationToken) =>
        Match(await handler.DeleteAsync(new DayPlanId(id), new BlockId(blockId), cancellationToken), plan => plan.ToResponse());

    private static async Task<IResult> AddSlide(Guid id, Guid blockId, SlideRequest request, SlidesHandler handler, CancellationToken cancellationToken) =>
        Match(
            await handler.AddAsync(new DayPlanId(id), new BlockId(blockId), request.Layout, request.ToDefinitions(), cancellationToken),
            plan => plan.ToResponse());

    private static async Task<IResult> UpdateSlide(Guid id, Guid blockId, Guid slideId, SlideRequest request, SlidesHandler handler, CancellationToken cancellationToken) =>
        Match(
            await handler.UpdateAsync(new DayPlanId(id), new BlockId(blockId), new SlideId(slideId), request.Layout, request.ToDefinitions(), cancellationToken),
            plan => plan.ToResponse());

    private static async Task<IResult> DeleteSlide(Guid id, Guid blockId, Guid slideId, SlidesHandler handler, CancellationToken cancellationToken) =>
        Match(
            await handler.DeleteAsync(new DayPlanId(id), new BlockId(blockId), new SlideId(slideId), cancellationToken),
            plan => plan.ToResponse());

    private static async Task<IResult> ReorderSlides(Guid id, Guid blockId, ReorderRequest request, SlidesHandler handler, CancellationToken cancellationToken) =>
        Match(
            await handler.ReorderAsync(new DayPlanId(id), new BlockId(blockId), request.Ids.Select(value => new SlideId(value)).ToList(), cancellationToken),
            plan => plan.ToResponse());

    private static IResult Match<T>(Result<T> result, Func<T, object> map) =>
        result.IsSuccess ? Results.Ok(map(result.Value)) : result.Error.ToProblem();

    private static IResult Match(Result result) =>
        result.IsSuccess ? Results.NoContent() : result.Error.ToProblem();
}
