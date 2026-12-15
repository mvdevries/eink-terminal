using System.Globalization;
using System.Text;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Application.Features.Rendering;

public interface IRenderCatalog
{
    Task<RenderPage> ListAsync(RenderQuery query, CancellationToken cancellationToken);

    Task<RenderDetail?> GetAsync(RenderId id, CancellationToken cancellationToken);

    Task<RenderImageContent?> GetImageAsync(RenderId id, CancellationToken cancellationToken);
}

public sealed class RenderCatalog(IRenderRepository repository, IImageStore imageStore, IRenderLabels labels) : IRenderCatalog
{
    private const int DefaultTake = 50;
    private const int MaxTake = 200;

    public async Task<RenderPage> ListAsync(RenderQuery query, CancellationToken cancellationToken)
    {
        var take = query.Take <= 0 ? DefaultTake : Math.Min(query.Take, MaxTake);
        var before = RenderCursor.Decode(query.Cursor);
        var items = await repository.ListPageAsync(query.Status, query.AppId, before, take + 1, cancellationToken);

        if (items.Count <= take)
        {
            return new RenderPage(items, null, await LabelsOfAsync(items, cancellationToken));
        }

        var page = items.Take(take).ToList();
        return new RenderPage(page, RenderCursor.Encode(page[^1].CreatedAt), await LabelsOfAsync(page, cancellationToken));
    }

    public async Task<RenderDetail?> GetAsync(RenderId id, CancellationToken cancellationToken)
    {
        var render = await repository.GetAsync(id, cancellationToken);
        if (render is null)
        {
            return null;
        }

        var previous = await repository.FindNeighbourAsync(render.CreatedAt, newer: false, cancellationToken);
        var next = await repository.FindNeighbourAsync(render.CreatedAt, newer: true, cancellationToken);
        var viewLabels = await LabelsOfAsync([render], cancellationToken);
        var view = render.ViewId is { } viewId && viewLabels.TryGetValue(viewId, out var label) ? label : null;
        var placement = render.SlideViewId is { } slideViewId
            ? await labels.FindPlacementAsync(slideViewId, cancellationToken)
            : null;
        return new RenderDetail(render, previous, next, view, placement);
    }

    private Task<IReadOnlyDictionary<ViewId, RenderViewLabel>> LabelsOfAsync(IReadOnlyList<Render> renders, CancellationToken cancellationToken)
    {
        var viewIds = renders
            .Where(render => render.ViewId is not null)
            .Select(render => render.ViewId!.Value)
            .Distinct()
            .ToList();
        return labels.FindViewLabelsAsync(viewIds, cancellationToken);
    }

    public async Task<RenderImageContent?> GetImageAsync(RenderId id, CancellationToken cancellationToken)
    {
        var render = await repository.GetAsync(id, cancellationToken);
        if (render?.ImagePath is not { } imagePath)
        {
            return null;
        }

        var stream = await imageStore.OpenReadAsync(imagePath, cancellationToken);
        if (stream is null)
        {
            return null;
        }

        await using (stream)
        {
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory, cancellationToken);
            return new RenderImageContent(memory.ToArray(), render.Filename);
        }
    }
}

internal static class RenderCursor
{
    public static string Encode(DateTimeOffset createdAt) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(createdAt.UtcTicks.ToString(CultureInfo.InvariantCulture)));

    public static DateTimeOffset? Decode(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor))
        {
            return null;
        }

        try
        {
            var text = Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
            return new DateTimeOffset(long.Parse(text, CultureInfo.InvariantCulture), TimeSpan.Zero);
        }
        catch (Exception exception) when (exception is FormatException or OverflowException or ArgumentException)
        {
            return null;
        }
    }
}
