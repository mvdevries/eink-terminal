using EinkTerminal.Api.Contracts.Platform;

namespace EinkTerminal.Api.Endpoints.Platform;

public sealed class SettingsEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Settings");
        group.MapGet("settings", () => EndpointResults.NotImplementedYet())
            .WithName("GetSettings").Produces<SettingsResponse>();
        group.MapPut("settings", (UpdateSettingsRequest request) => EndpointResults.NotImplementedYet())
            .WithName("UpdateSettings").Produces<SettingsResponse>();
    }
}
