namespace EinkTerminal.Api.Endpoints.Internal;

public sealed class InternalRenderEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapInternal();
        group.MapGet("render/slides/{slideId:guid}", (Guid slideId) => EndpointResults.NotImplementedYet());
        group.MapGet("render/system/{name}", (string name) => EndpointResults.NotImplementedYet());
        group.MapGet("apps/{slug}/{**path}", (string slug, string path) => EndpointResults.NotImplementedYet());
    }
}
