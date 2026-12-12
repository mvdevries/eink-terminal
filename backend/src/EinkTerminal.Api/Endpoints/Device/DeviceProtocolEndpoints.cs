using EinkTerminal.Api.Contracts.Device;

namespace EinkTerminal.Api.Endpoints.Device;

public sealed class DeviceProtocolEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapDevice();
        group.MapGet("setup", () => EndpointResults.NotImplementedYet())
            .WithName("DeviceSetup").Produces<SetupResponse>();
        group.MapGet("display", () => EndpointResults.NotImplementedYet())
            .WithName("DeviceDisplay").Produces<DisplayResponse>();
        group.MapGet("display/current", () => EndpointResults.NotImplementedYet())
            .WithName("DeviceDisplayCurrent").Produces<DisplayResponse>();
        group.MapPost("log", (LogRequest request) => EndpointResults.NotImplementedYet())
            .WithName("DeviceLog").Produces(StatusCodes.Status204NoContent);
        group.MapGet("images/{filename}", (string filename) => EndpointResults.NotImplementedYet())
            .WithName("DeviceImage").Produces(StatusCodes.Status200OK, contentType: "image/png");
    }
}
