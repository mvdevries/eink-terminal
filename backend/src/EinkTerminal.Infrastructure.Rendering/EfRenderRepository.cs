using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class EfRenderRepository(DatabaseContext context) : IRenderRepository
{
    private const int DefaultRetentionHours = 1;

    public async Task<Render?> FindFirstOkByContentHashAsync(string contentHash, CancellationToken cancellationToken) =>
        await context.Renders.AsNoTracking()
            .Where(render => render.Status == RenderStatus.Ok && render.ContentHash == contentHash)
            .OrderBy(render => render.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(Render render, CancellationToken cancellationToken)
    {
        context.Renders.Add(render);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExtendExpiryAsync(RenderId id, DateTimeOffset expiresAt, CancellationToken cancellationToken)
    {
        var render = await context.Renders.FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (render is null)
        {
            return;
        }

        render.ExtendExpiry(expiresAt);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Render?> GetAsync(RenderId id, CancellationToken cancellationToken) =>
        await context.Renders.AsNoTracking().FirstOrDefaultAsync(render => render.Id == id, cancellationToken);

    public async Task<Render?> FindLatestOkForPlacementAsync(SlideViewId slideViewId, CancellationToken cancellationToken) =>
        await context.Renders.AsNoTracking()
            .Where(render => render.Status == RenderStatus.Ok && render.SlideViewId == slideViewId)
            .OrderByDescending(render => render.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<Render?> FindLatestForPlacementAsync(SlideViewId slideViewId, CancellationToken cancellationToken) =>
        await context.Renders.AsNoTracking()
            .Where(render => render.SlideViewId == slideViewId)
            .OrderByDescending(render => render.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<Render>> ListPageAsync(RenderStatus? status, AppId? appId, DateTimeOffset? beforeCreatedAt, int take, CancellationToken cancellationToken)
    {
        var query = context.Renders.AsNoTracking().AsQueryable();

        if (status is not null)
        {
            query = query.Where(render => render.Status == status);
        }

        if (appId is { } filterAppId)
        {
            var appViewIds = await context.Apps.AsNoTracking()
                .Where(app => app.Id == filterAppId)
                .SelectMany(app => app.Views)
                .Select(view => view.Id)
                .ToListAsync(cancellationToken);

            query = query.Where(render => appViewIds.Contains(render.ViewId!.Value));
        }

        if (beforeCreatedAt is not null)
        {
            query = query.Where(render => render.CreatedAt < beforeCreatedAt);
        }

        return await query
            .OrderByDescending(render => render.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<RenderNeighbour?> FindNeighbourAsync(DateTimeOffset createdAt, bool newer, CancellationToken cancellationToken)
    {
        var query = newer
            ? context.Renders.AsNoTracking().Where(render => render.CreatedAt > createdAt).OrderBy(render => render.CreatedAt)
            : context.Renders.AsNoTracking().Where(render => render.CreatedAt < createdAt).OrderByDescending(render => render.CreatedAt);

        var neighbours = await query
            .Select(render => new RenderNeighbour(render.Id, render.CreatedAt))
            .Take(1)
            .ToListAsync(cancellationToken);
        return neighbours.Count > 0 ? neighbours[0] : null;
    }

    public async Task<IReadOnlyList<Render>> ListExpiredAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        await context.Renders.Where(render => render.ExpiresAt < now).ToListAsync(cancellationToken);

    public async Task<bool> AnyReferencingImageAsync(string imagePath, CancellationToken cancellationToken) =>
        await context.Renders.AnyAsync(render => render.ImagePath == imagePath, cancellationToken);

    public async Task RemoveRangeAsync(IReadOnlyList<Render> renders, CancellationToken cancellationToken)
    {
        context.Renders.RemoveRange(renders);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GetRetentionHoursAsync(CancellationToken cancellationToken)
    {
        var hours = await context.SystemSettings.AsNoTracking()
            .Select(settings => (int?)settings.RetentionHours)
            .FirstOrDefaultAsync(cancellationToken);

        return hours is > 0 ? hours.Value : DefaultRetentionHours;
    }
}
