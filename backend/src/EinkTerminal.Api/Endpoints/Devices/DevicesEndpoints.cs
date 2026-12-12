using EinkTerminal.Api.Contracts.Devices;

namespace EinkTerminal.Api.Endpoints.Devices;

public sealed class DevicesEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Devices");
        group.MapGet("devices", () => EndpointResults.NotImplementedYet())
            .WithName("GetDevices").Produces<IReadOnlyList<DeviceResponse>>();
        group.MapGet("devices/{id:guid}", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("GetDevice").Produces<DeviceResponse>();
        group.MapPost("devices/{id:guid}/claim", (Guid id, ClaimDeviceRequest request) => EndpointResults.NotImplementedYet())
            .WithName("ClaimDevice").Produces<DeviceResponse>();
        group.MapPut("devices/{id:guid}", (Guid id, UpdateDeviceRequest request) => EndpointResults.NotImplementedYet())
            .WithName("UpdateDevice").Produces<DeviceResponse>();
        group.MapDelete("devices/{id:guid}", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("DeleteDevice").Produces(StatusCodes.Status204NoContent);
        group.MapGet("devices/{id:guid}/logs", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("GetDeviceLogs").Produces<IReadOnlyList<DeviceLogResponse>>();
        group.MapGet("devices/{id:guid}/current", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("GetCurrentDisplay").Produces<CurrentDisplayResponse>();
    }
}
