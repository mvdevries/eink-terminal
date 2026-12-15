using System.Globalization;
using EinkTerminal.Api.Contracts.Rendering;
using EinkTerminal.Api.Extensions;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Api.Endpoints.Rendering;

public sealed class RenderingEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Renders");

        group.MapGet("renders", GetRenders)
            .WithName("GetRenders").Produces<RenderPageResponse>();
        group.MapGet("renders/{id:guid}", GetRender)
            .WithName("GetRender").Produces<RenderResponse>().Produces(StatusCodes.Status404NotFound);
        group.MapGet("renders/{id:guid}/image", GetRenderImage)
            .WithName("GetRenderImage").Produces(StatusCodes.Status200OK, contentType: "image/png").Produces(StatusCodes.Status404NotFound);
        group.MapPost("renders", RenderNow)
            .WithName("RenderNow").Produces<RenderResponse>().Produces(StatusCodes.Status400BadRequest);
    }

    private static async Task<IResult> GetRenders(string? status, Guid? appId, string? cursor, int? take, IRenderCatalog catalog, CancellationToken cancellationToken)
    {
        var parsedStatus = ParseStatus(status);
        if (status is not null && parsedStatus is null)
        {
            return Error.Invalid("render.invalid_status", "Unknown render status filter.").ToProblem();
        }

        var page = await catalog.ListAsync(new RenderQuery(parsedStatus, cursor, take ?? 0, appId is { } id ? new AppId(id) : null), cancellationToken);
        var items = page.Items.Select(render => ToSummary(render, page.Labels)).ToList();
        return Results.Ok(new RenderPageResponse(items, page.NextCursor));
    }

    private static async Task<IResult> GetRender(Guid id, IRenderCatalog catalog, CancellationToken cancellationToken)
    {
        var detail = await catalog.GetAsync(new RenderId(id), cancellationToken);
        return detail is null
            ? Error.NotFound("render.not_found", "The render was not found.").ToProblem()
            : Results.Ok(ToResponse(detail));
    }

    private static async Task<IResult> GetRenderImage(Guid id, IRenderCatalog catalog, CancellationToken cancellationToken)
    {
        var image = await catalog.GetImageAsync(new RenderId(id), cancellationToken);
        return image is null
            ? Error.NotFound("render.image_not_found", "The render image was not found.").ToProblem()
            : Results.File(image.Bytes, "image/png", $"{image.Filename}.png");
    }

    private static async Task<IResult> RenderNow(OnDemandRenderRequest request, IRenderPipeline pipeline, IInternalViewUrlBuilder urlBuilder, CancellationToken cancellationToken)
    {
        if (request.SlideId is not { } slideId)
        {
            return Error.Invalid("render.slide_required", "A slideId is required to render on demand.").ToProblem();
        }

        var settings = request.Settings?.GetRawText() ?? string.Empty;
        var target = new RenderTarget(
            urlBuilder.ForSlide(new SlideId(slideId)),
            $"slide:{slideId}|{settings}|{SlideCompositionHtml.FullWidth}x{SlideCompositionHtml.FullHeight}",
            "slide",
            request.ViewId is { } viewId ? new ViewId(viewId) : null,
            request.SlideViewId is { } slideViewId ? new SlideViewId(slideViewId) : null,
            SlideCompositionHtml.FullWidth,
            SlideCompositionHtml.FullHeight);

        var render = await pipeline.RenderAsync(target, cancellationToken);
        return Results.Ok(ToResponse(new RenderDetail(render, null, null, null, null)));
    }

    private static RenderStatus? ParseStatus(string? status) =>
        status is null
            ? null
            : Enum.TryParse<RenderStatus>(status, ignoreCase: true, out var parsed) ? parsed : null;

    private static RenderSummaryResponse ToSummary(Render render, IReadOnlyDictionary<ViewId, RenderViewLabel> labels)
    {
        var label = render.ViewId is { } viewId && labels.TryGetValue(viewId, out var found) ? found : null;
        return new(
            render.Id.Value,
            render.ViewId?.Value,
            label?.AppName,
            label?.ViewName,
            render.Status,
            render.DurationMs,
            render.CreatedAt,
            render.ContentHash,
            render.ModifiedAt > render.CreatedAt ? render.ModifiedAt : render.CreatedAt);
    }

    private static RenderResponse ToResponse(RenderDetail detail)
    {
        var render = detail.Render;
        return new RenderResponse(
            render.Id.Value,
            render.ViewId?.Value,
            render.SlideViewId?.Value,
            render.Width,
            render.Height,
            render.ContentHash,
            render.Filename,
            render.DurationMs,
            render.Status,
            render.Error,
            render.CreatedAt,
            render.ExpiresAt,
            detail.Previous?.Id.Value,
            detail.Next?.Id.Value,
            detail.Previous?.CreatedAt,
            detail.Next?.CreatedAt,
            detail.View?.AppName,
            detail.View?.ViewName,
            detail.Placement?.DayPlanName,
            detail.Placement?.Start.ToString("HH:mm", CultureInfo.InvariantCulture),
            detail.Placement?.End.ToString("HH:mm", CultureInfo.InvariantCulture));
    }
}
