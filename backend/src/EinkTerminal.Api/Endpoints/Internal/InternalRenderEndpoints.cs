using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Api.Endpoints.Internal;

public sealed class InternalRenderEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapInternal();
        group.MapGet("render/slides/{slideId:guid}", RenderSlide);
    }

    private static async Task<IResult> RenderSlide(Guid slideId, ISlideComposer composer, CancellationToken cancellationToken)
    {
        var model = await composer.ComposeAsync(new SlideId(slideId), cancellationToken);
        return model is null
            ? Results.NotFound()
            : Results.Content(SlideCompositionHtml.Build(model), "text/html; charset=utf-8");
    }
}
