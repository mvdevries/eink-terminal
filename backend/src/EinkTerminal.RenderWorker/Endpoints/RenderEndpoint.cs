using System.Diagnostics;
using System.Globalization;
using EinkTerminal.RenderWorker.Contracts;
using EinkTerminal.RenderWorker.Rendering;

namespace EinkTerminal.RenderWorker.Endpoints;

public static class RenderEndpoint
{
    private const int MaxDimension = 4096;

    public static IEndpointRouteBuilder MapRenderEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost(RenderContract.RenderPath, RenderAsync)
            .WithName("Render")
            .Produces(StatusCodes.Status200OK, contentType: RenderContract.ImageContentType);

        return app;
    }

    private static async Task<IResult> RenderAsync(
        RenderRequest request,
        RenderService renderService,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        if (!IsValid(request))
        {
            return Results.Problem(
                title: "invalid_request",
                detail: "Url must be an absolute http(s) address and Width/Height must be positive.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var stopwatch = Stopwatch.StartNew();
        var encoded = await renderService.RenderAsync(request, cancellationToken);
        stopwatch.Stop();

        if (!encoded.WithinSizeLimit)
        {
            return Results.Problem(
                title: "render_too_large",
                detail: "The rendered image exceeds the device size limit.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        httpContext.Response.Headers[RenderContract.DurationHeader] =
            ((long)stopwatch.Elapsed.TotalMilliseconds).ToString(CultureInfo.InvariantCulture);

        return Results.Bytes(encoded.Bytes, RenderContract.ImageContentType);
    }

    private static bool IsValid(RenderRequest request) =>
        !string.IsNullOrWhiteSpace(request.Url)
        && Uri.TryCreate(request.Url, UriKind.Absolute, out var uri)
        && uri.Scheme is "http" or "https"
        && request.Width is > 0 and <= MaxDimension
        && request.Height is > 0 and <= MaxDimension;
}
