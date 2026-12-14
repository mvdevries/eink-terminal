using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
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
        Guid? view,
        string? state,
        IAppFileProvider fileProvider,
        ISlideComposer composer,
        IStandaloneViewSource viewSource,
        CancellationToken cancellationToken)
    {
        var file = fileProvider.Resolve(slug, path);
        if (file is null)
        {
            return Results.NotFound();
        }

        if (!IsHtml(file.ContentType))
        {
            return Results.File(file.AbsolutePath, file.ContentType);
        }

        var payload = await ResolvePayloadAsync(composer, viewSource, slide, position, view, DeviceScreenState.TryParse(state), cancellationToken);
        if (payload is null)
        {
            return Results.File(file.AbsolutePath, file.ContentType);
        }

        var document = await File.ReadAllTextAsync(file.AbsolutePath, cancellationToken);
        return Results.Content(AppViewHtml.Inject(document, payload), "text/html; charset=utf-8");
    }

    private static Task<string?> ResolvePayloadAsync(
        ISlideComposer composer,
        IStandaloneViewSource viewSource,
        Guid? slide,
        ViewPosition? position,
        Guid? view,
        DeviceScreenState? deviceState,
        CancellationToken cancellationToken)
    {
        if (slide is not null && position is not null)
        {
            return ResolveSlidePayloadAsync(composer, new SlideId(slide.Value), position.Value, cancellationToken);
        }

        return view is not null
            ? ResolveViewPayloadAsync(viewSource, new ViewId(view.Value), deviceState, cancellationToken)
            : Task.FromResult<string?>(null);
    }

    private static async Task<string?> ResolveSlidePayloadAsync(
        ISlideComposer composer,
        SlideId slideId,
        ViewPosition position,
        CancellationToken cancellationToken)
    {
        var model = await composer.ComposeAsync(slideId, cancellationToken);
        return model?.Views.FirstOrDefault(candidate => candidate.Position == position)?.SettingsJson;
    }

    private static async Task<string?> ResolveViewPayloadAsync(
        IStandaloneViewSource viewSource,
        ViewId viewId,
        DeviceScreenState? deviceState,
        CancellationToken cancellationToken)
    {
        var standalone = await viewSource.ResolveAsync(viewId, refreshData: false, cancellationToken);
        return standalone is null
            ? null
            : SlideSettingsPayload.Build(standalone.View.EffectiveSettings, standalone.Data, deviceState);
    }

    private static bool IsHtml(string contentType) =>
        contentType.StartsWith("text/html", StringComparison.OrdinalIgnoreCase);
}
