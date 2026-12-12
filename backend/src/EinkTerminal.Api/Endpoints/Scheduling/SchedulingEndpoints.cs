using EinkTerminal.Api.Contracts.Scheduling;

namespace EinkTerminal.Api.Endpoints.Scheduling;

public sealed class SchedulingEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Scheduling");
        group.MapGet("devices/{deviceId:guid}/schedule", (Guid deviceId) => EndpointResults.NotImplementedYet())
            .WithName("GetSchedule").Produces<ScheduleResponse>();
        group.MapPut("schedules/{id:guid}/days", (Guid id, SetScheduleDaysRequest request) => EndpointResults.NotImplementedYet())
            .WithName("SetScheduleDays").Produces<ScheduleResponse>();
        group.MapGet("schedules/{id:guid}/day-plans", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("GetDayPlans").Produces<IReadOnlyList<DayPlanSummaryResponse>>();
        group.MapPost("schedules/{id:guid}/day-plans", (Guid id, CreateDayPlanRequest request) => EndpointResults.NotImplementedYet())
            .WithName("CreateDayPlan").Produces<DayPlanResponse>();
        group.MapGet("day-plans/{id:guid}", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("GetDayPlan").Produces<DayPlanResponse>();
        group.MapPut("day-plans/{id:guid}", (Guid id, RenameDayPlanRequest request) => EndpointResults.NotImplementedYet())
            .WithName("RenameDayPlan").Produces<DayPlanResponse>();
        group.MapDelete("day-plans/{id:guid}", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("DeleteDayPlan").Produces(StatusCodes.Status204NoContent);
        group.MapPost("day-plans/{id:guid}/blocks", (Guid id, BlockRequest request) => EndpointResults.NotImplementedYet())
            .WithName("AddBlock").Produces<DayPlanResponse>();
        group.MapPut("day-plans/{id:guid}/blocks/{blockId:guid}", (Guid id, Guid blockId, BlockRequest request) => EndpointResults.NotImplementedYet())
            .WithName("UpdateBlock").Produces<DayPlanResponse>();
        group.MapDelete("day-plans/{id:guid}/blocks/{blockId:guid}", (Guid id, Guid blockId) => EndpointResults.NotImplementedYet())
            .WithName("DeleteBlock").Produces<DayPlanResponse>();
        group.MapPost("day-plans/{id:guid}/blocks/{blockId:guid}/slides", (Guid id, Guid blockId, SlideRequest request) => EndpointResults.NotImplementedYet())
            .WithName("AddSlide").Produces<DayPlanResponse>();
        group.MapPut("day-plans/{id:guid}/blocks/{blockId:guid}/slides/{slideId:guid}", (Guid id, Guid blockId, Guid slideId, SlideRequest request) => EndpointResults.NotImplementedYet())
            .WithName("UpdateSlide").Produces<DayPlanResponse>();
        group.MapDelete("day-plans/{id:guid}/blocks/{blockId:guid}/slides/{slideId:guid}", (Guid id, Guid blockId, Guid slideId) => EndpointResults.NotImplementedYet())
            .WithName("DeleteSlide").Produces<DayPlanResponse>();
        group.MapPut("day-plans/{id:guid}/blocks/{blockId:guid}/slides/order", (Guid id, Guid blockId, ReorderRequest request) => EndpointResults.NotImplementedYet())
            .WithName("ReorderSlides").Produces<DayPlanResponse>();
    }
}
