using EinkTerminal.Api.Contracts.Rendering;

namespace EinkTerminal.Api.Endpoints.Rendering;

public sealed class RenderingEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Renders");
        group.MapGet("renders", (Guid? appId, string? status, string? cursor, int? take) => EndpointResults.NotImplementedYet())
            .WithName("GetRenders").Produces<RenderPageResponse>();
        group.MapGet("renders/{id:guid}", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("GetRender").Produces<RenderResponse>();
        group.MapGet("renders/{id:guid}/image", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("GetRenderImage").Produces(StatusCodes.Status200OK, contentType: "image/png");
        group.MapPost("renders", (OnDemandRenderRequest request) => EndpointResults.NotImplementedYet())
            .WithName("RenderNow").Produces<RenderResponse>();
    }
}
