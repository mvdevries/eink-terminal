using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Api.Endpoints.Internal;

public sealed class InternalAppViewEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapInternal();
        group.MapGet("apps/{slug}/{**path}", ServeAppView);
    }

    private static async Task<IResult> ServeAppView(
        string slug,
        string path,
        Guid? slide,
        ViewPosition? position,
        IAppFileProvider fileProvider,
        ISlideComposer composer,
        CancellationToken cancellationToken)
    {
        var file = fileProvider.Resolve(slug, path);
        if (file is null)
        {
            return Results.NotFound();
        }

        if (slide is null || position is null || !IsHtml(file.ContentType))
        {
            return Results.File(file.AbsolutePath, file.ContentType);
        }

        var payload = await ResolvePayloadAsync(composer, new SlideId(slide.Value), position.Value, cancellationToken);
        if (payload is null)
        {
            return Results.File(file.AbsolutePath, file.ContentType);
        }

        var document = await File.ReadAllTextAsync(file.AbsolutePath, cancellationToken);
        return Results.Content(AppViewHtml.Inject(document, payload), "text/html; charset=utf-8");
    }

    private static async Task<string?> ResolvePayloadAsync(
        ISlideComposer composer,
        SlideId slideId,
        ViewPosition position,
        CancellationToken cancellationToken)
    {
        var model = await composer.ComposeAsync(slideId, cancellationToken);
        return model?.Views.FirstOrDefault(view => view.Position == position)?.SettingsJson;
    }

    private static bool IsHtml(string contentType) =>
        contentType.StartsWith("text/html", StringComparison.OrdinalIgnoreCase);
}
