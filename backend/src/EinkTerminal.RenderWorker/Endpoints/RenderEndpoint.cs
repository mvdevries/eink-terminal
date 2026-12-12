using EinkTerminal.RenderWorker.Contracts;

namespace EinkTerminal.RenderWorker.Endpoints;

public static class RenderEndpoint
{
    public static IEndpointRouteBuilder MapRenderEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost(RenderContract.RenderPath, (RenderRequest request) =>
                Results.Problem(title: "not_implemented", detail: "Rendering is built in track B6.", statusCode: StatusCodes.Status501NotImplemented))
            .WithName("Render")
            .Produces(StatusCodes.Status200OK, contentType: RenderContract.ImageContentType);

        return app;
    }
}
