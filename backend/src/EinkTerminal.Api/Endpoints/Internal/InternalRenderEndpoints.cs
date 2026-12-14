using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Api.Endpoints.Internal;

public sealed class InternalRenderEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapInternal();
        group.MapGet("render/slides/{slideId:guid}", RenderSlide);
        group.MapGet("render/views/{viewId:guid}", RenderView);
    }

    private static async Task<IResult> RenderSlide(Guid slideId, ISlideComposer composer, CancellationToken cancellationToken)
    {
        var model = await composer.ComposeAsync(new SlideId(slideId), cancellationToken);
        return model is null
            ? Results.NotFound()
            : Results.Content(SlideCompositionHtml.Build(model), "text/html; charset=utf-8");
    }

    private static async Task<IResult> RenderView(
        Guid viewId,
        string? state,
        IStandaloneViewSource viewSource,
        IInternalViewUrlBuilder urlBuilder,
        CancellationToken cancellationToken)
    {
        var standalone = await viewSource.ResolveAsync(new ViewId(viewId), refreshData: false, cancellationToken);
        if (standalone is null)
        {
            return Results.NotFound();
        }

        var deviceState = DeviceScreenState.TryParse(state);
        var model = ViewCompositionFactory.ToComposition(standalone.View, urlBuilder, standalone.Data, deviceState);
        return Results.Content(SlideCompositionHtml.Build(model), "text/html; charset=utf-8");
    }
}
