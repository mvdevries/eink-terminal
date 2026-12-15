using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Testing;

public sealed class InMemoryRenderRepository : IRenderRepository
{
    private readonly List<Render> _renders = [];

    public int RetentionHours { get; set; } = 7;

    private readonly Dictionary<AppId, HashSet<ViewId>> _appViews = [];

    public IReadOnlyList<Render> Stored => _renders;

    public void RegisterAppViews(AppId appId, params ViewId[] viewIds) =>
        _appViews[appId] = [.. viewIds];

    public Task<Render?> FindFirstOkByContentHashAsync(string contentHash, CancellationToken cancellationToken) =>
        Task.FromResult(_renders
            .Where(render => render.Status == RenderStatus.Ok && render.ContentHash == contentHash)
            .OrderBy(render => render.CreatedAt)
            .FirstOrDefault());

    public Task AddAsync(Render render, CancellationToken cancellationToken)
    {
        _renders.Add(render);
        return Task.CompletedTask;
    }

    public Task ExtendExpiryAsync(RenderId id, DateTimeOffset expiresAt, CancellationToken cancellationToken)
    {
        _renders.FirstOrDefault(render => render.Id == id)?.ExtendExpiry(expiresAt);
        return Task.CompletedTask;
    }

    public Task<Render?> GetAsync(RenderId id, CancellationToken cancellationToken) =>
        Task.FromResult(_renders.FirstOrDefault(render => render.Id == id));

    public Task<Render?> FindLatestOkForPlacementAsync(SlideViewId slideViewId, CancellationToken cancellationToken) =>
        Task.FromResult(_renders
            .Where(render => render.Status == RenderStatus.Ok && render.SlideViewId == slideViewId)
            .OrderBy(render => render.CreatedAt)
            .LastOrDefault());

    public Task<Render?> FindLatestForPlacementAsync(SlideViewId slideViewId, CancellationToken cancellationToken) =>
        Task.FromResult(_renders
            .Where(render => render.SlideViewId == slideViewId)
            .OrderBy(render => render.CreatedAt)
            .LastOrDefault());

    public Task<IReadOnlyList<Render>> ListPageAsync(RenderStatus? status, AppId? appId, DateTimeOffset? beforeCreatedAt, int take, CancellationToken cancellationToken)
    {
        IEnumerable<Render> query = _renders.OrderByDescending(render => render.CreatedAt);
        if (status is not null)
        {
            query = query.Where(render => render.Status == status);
        }

        if (appId is { } filterAppId)
        {
            var appViewIds = _appViews.GetValueOrDefault(filterAppId) ?? [];
            query = query.Where(render => render.ViewId is { } viewId && appViewIds.Contains(viewId));
        }

        if (beforeCreatedAt is not null)
        {
            query = query.Where(render => render.CreatedAt < beforeCreatedAt);
        }

        return Task.FromResult<IReadOnlyList<Render>>(query.Take(take).ToList());
    }

    public Task<RenderNeighbour?> FindNeighbourAsync(DateTimeOffset createdAt, bool newer, CancellationToken cancellationToken)
    {
        var candidates = newer
            ? _renders.Where(render => render.CreatedAt > createdAt).OrderBy(render => render.CreatedAt)
            : _renders.Where(render => render.CreatedAt < createdAt).OrderByDescending(render => render.CreatedAt);
        var result = candidates.Select(render => new RenderNeighbour(render.Id, render.CreatedAt)).FirstOrDefault();
        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<Render>> ListExpiredAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Render>>(_renders.Where(render => render.ExpiresAt < now).ToList());

    public Task<bool> AnyReferencingImageAsync(string imagePath, CancellationToken cancellationToken) =>
        Task.FromResult(_renders.Any(render => render.ImagePath == imagePath));

    public Task RemoveRangeAsync(IReadOnlyList<Render> renders, CancellationToken cancellationToken)
    {
        foreach (var render in renders)
        {
            _renders.Remove(render);
        }

        return Task.CompletedTask;
    }

    public Task<int> GetRetentionHoursAsync(CancellationToken cancellationToken) =>
        Task.FromResult(RetentionHours);
}
