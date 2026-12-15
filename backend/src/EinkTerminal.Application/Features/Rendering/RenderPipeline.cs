using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;
using Microsoft.Extensions.Logging;

namespace EinkTerminal.Application.Features.Rendering;

public interface IRenderPipeline
{
    Task<Render> RenderAsync(RenderTarget target, CancellationToken cancellationToken);
}

public sealed class RenderPipeline(
    IRenderRepository repository,
    IRenderClient renderClient,
    IImageStore imageStore,
    IScreenNumbers screenNumbers,
    TimeProvider timeProvider,
    ILogger<RenderPipeline> logger) : IRenderPipeline
{
    private const int DefaultRetentionHours = 1;
    private const int MaxErrorLength = 1024;

    public async Task<Render> RenderAsync(RenderTarget target, CancellationToken cancellationToken)
    {
        var contentHash = ContentHash.Compute(target.ContentKey);
        var now = timeProvider.GetUtcNow();
        var retentionHours = await repository.GetRetentionHoursAsync(cancellationToken);
        var expiresAt = now.AddHours(retentionHours <= 0 ? DefaultRetentionHours : retentionHours);

        var deduped = await TryDedupeAsync(target, contentHash, expiresAt, cancellationToken);
        if (deduped is not null)
        {
            return deduped;
        }

        try
        {
            var rendered = await renderClient.RenderAsync(target.Url, target.Width, target.Height, cancellationToken);
            var numbers = await screenNumbers.ReserveVersionAsync(RenderFilename.ScreenIdentityOf(target), cancellationToken);
            var filename = RenderFilename.Build(target.Slug, numbers.Screen, numbers.Version, now.ToUnixTimeSeconds());
            var imagePath = await imageStore.SaveAsync($"{filename}.png", rendered.Png, cancellationToken);
            var render = Render.Succeeded(
                target.ViewId,
                target.SlideViewId,
                target.Width,
                target.Height,
                imagePath,
                contentHash,
                filename,
                rendered.DurationMs,
                expiresAt);
            await repository.AddAsync(render, cancellationToken);
            return render;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Render failed for internal view {Url}.", target.Url);
            var failed = Render.Failed(
                target.ViewId,
                target.SlideViewId,
                target.Width,
                target.Height,
                Truncate(exception.Message),
                0,
                expiresAt);
            await repository.AddAsync(failed, cancellationToken);
            return failed;
        }
    }

    private async Task<Render?> TryDedupeAsync(RenderTarget target, string contentHash, DateTimeOffset expiresAt, CancellationToken cancellationToken)
    {
        var existing = await ReusableRender.FindAsync(repository, imageStore, contentHash, cancellationToken);
        if (existing?.ImagePath is not { } imagePath)
        {
            return null;
        }

        var current = await FindCurrentRenderOfTargetAsync(target, existing, cancellationToken);
        if (current is not null)
        {
            await KeepAliveAsync(current, expiresAt, cancellationToken);
            return current;
        }

        var render = Render.Succeeded(
            target.ViewId,
            target.SlideViewId,
            target.Width,
            target.Height,
            imagePath,
            contentHash,
            existing.Filename,
            0,
            expiresAt);
        await repository.AddAsync(render, cancellationToken);
        return render;
    }

    private async Task<Render?> FindCurrentRenderOfTargetAsync(RenderTarget target, Render existing, CancellationToken cancellationToken)
    {
        if (target.SlideViewId is not { } slideViewId)
        {
            return existing;
        }

        var latest = await repository.FindLatestForPlacementAsync(slideViewId, cancellationToken);
        return IsSameOkImage(latest, existing) ? latest : null;
    }

    private static bool IsSameOkImage(Render? candidate, Render existing) =>
        candidate is { Status: RenderStatus.Ok }
        && candidate.ContentHash == existing.ContentHash
        && candidate.ImagePath == existing.ImagePath;

    private async Task KeepAliveAsync(Render render, DateTimeOffset expiresAt, CancellationToken cancellationToken)
    {
        if (render.ExpiresAt < expiresAt)
        {
            await repository.ExtendExpiryAsync(render.Id, expiresAt, cancellationToken);
            render.ExtendExpiry(expiresAt);
        }
    }

    private static string Truncate(string value) =>
        value.Length <= MaxErrorLength ? value : value[..MaxErrorLength];
}
