using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public interface IRenderRepository
{
    Task<Render?> FindFirstOkByContentHashAsync(string contentHash, CancellationToken cancellationToken);

    Task AddAsync(Render render, CancellationToken cancellationToken);

    Task ExtendExpiryAsync(RenderId id, DateTimeOffset expiresAt, CancellationToken cancellationToken);

    Task<Render?> GetAsync(RenderId id, CancellationToken cancellationToken);

    Task<Render?> FindLatestOkForPlacementAsync(SlideViewId slideViewId, CancellationToken cancellationToken);

    Task<Render?> FindLatestForPlacementAsync(SlideViewId slideViewId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Render>> ListPageAsync(RenderStatus? status, AppId? appId, DateTimeOffset? beforeCreatedAt, int take, CancellationToken cancellationToken);

    Task<RenderNeighbour?> FindNeighbourAsync(DateTimeOffset createdAt, bool newer, CancellationToken cancellationToken);

    Task<IReadOnlyList<Render>> ListExpiredAsync(DateTimeOffset now, CancellationToken cancellationToken);

    Task<bool> AnyReferencingImageAsync(string imagePath, CancellationToken cancellationToken);

    Task RemoveRangeAsync(IReadOnlyList<Render> renders, CancellationToken cancellationToken);

    Task<int> GetRetentionHoursAsync(CancellationToken cancellationToken);
}
