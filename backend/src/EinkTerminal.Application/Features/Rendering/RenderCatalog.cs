using System.Globalization;
using System.Text;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Application.Features.Rendering;

public interface IRenderCatalog
{
    Task<RenderPage> ListAsync(RenderQuery query, CancellationToken cancellationToken);

    Task<RenderDetail?> GetAsync(RenderId id, CancellationToken cancellationToken);

    Task<RenderImageContent?> GetImageAsync(RenderId id, CancellationToken cancellationToken);
}

public sealed class RenderCatalog(IRenderRepository repository, IImageStore imageStore) : IRenderCatalog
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
            return new RenderPage(items, null);
        }

        var page = items.Take(take).ToList();
        return new RenderPage(page, RenderCursor.Encode(page[^1].CreatedAt));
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
        return new RenderDetail(render, previous, next);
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
