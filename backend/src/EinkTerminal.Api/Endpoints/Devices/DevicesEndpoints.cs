using EinkTerminal.Api.Contracts.Devices;
using EinkTerminal.Api.Extensions;
using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Api.Endpoints.Devices;

public sealed class DevicesEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Devices");
        group.MapGet("devices", ListAsync)
            .WithName("GetDevices").Produces<IReadOnlyList<DeviceResponse>>();
        group.MapGet("devices/{id:guid}", GetAsync)
            .WithName("GetDevice").Produces<DeviceResponse>();
        group.MapPost("devices/{id:guid}/claim", ClaimAsync)
            .WithName("ClaimDevice").Produces<DeviceResponse>();
        group.MapPut("devices/{id:guid}", UpdateAsync)
            .WithName("UpdateDevice").Produces<DeviceResponse>();
        group.MapDelete("devices/{id:guid}", DeleteAsync)
            .WithName("DeleteDevice").Produces(StatusCodes.Status204NoContent);
        group.MapGet("devices/{id:guid}/logs", LogsAsync)
            .WithName("GetDeviceLogs").Produces<IReadOnlyList<DeviceLogResponse>>();
        group.MapGet("devices/{id:guid}/current", CurrentAsync)
            .WithName("GetCurrentDisplay").Produces<CurrentDisplayResponse>();
    }

    private static async Task<IResult> ListAsync(ManageDevices devices, CancellationToken cancellationToken)
    {
        var all = await devices.ListAsync(cancellationToken);
        return Results.Ok(all.Select(device => device.ToResponse()).ToList());
    }

    private static async Task<IResult> GetAsync(Guid id, ManageDevices devices, CancellationToken cancellationToken)
    {
        var result = await devices.GetAsync(id, cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value.ToResponse()) : result.Error.ToProblem();
    }

    private static async Task<IResult> ClaimAsync(
        Guid id,
        ClaimDeviceRequest request,
        ManageDevices devices,
        CancellationToken cancellationToken)
    {
        var result = await devices.ClaimAsync(id, request.Name, cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value.ToResponse()) : result.Error.ToProblem();
    }

    private static async Task<IResult> UpdateAsync(
        Guid id,
        UpdateDeviceRequest request,
        ManageDevices devices,
        CancellationToken cancellationToken)
    {
        var result = await devices.RenameAsync(id, request.Name, cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value.ToResponse()) : result.Error.ToProblem();
    }

    private static async Task<IResult> DeleteAsync(Guid id, ManageDevices devices, CancellationToken cancellationToken)
    {
        var result = await devices.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? Results.NoContent() : result.Error.ToProblem();
    }

    private static async Task<IResult> LogsAsync(
        Guid id,
        string? level,
        int? limit,
        ManageDevices devices,
        CancellationToken cancellationToken)
    {
        var result = await devices.LogsAsync(id, level, limit, cancellationToken);
        return result.IsSuccess
            ? Results.Ok(result.Value.Select(log => log.ToResponse()).ToList())
            : result.Error.ToProblem();
    }

    private static async Task<IResult> CurrentAsync(Guid id, ManageDevices devices, CancellationToken cancellationToken)
    {
        var result = await devices.CurrentAsync(id, cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value.ToCurrentResponse()) : result.Error.ToProblem();
    }
}
