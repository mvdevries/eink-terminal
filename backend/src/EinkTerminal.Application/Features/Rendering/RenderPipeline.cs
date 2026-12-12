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
    TimeProvider timeProvider,
    ILogger<RenderPipeline> logger) : IRenderPipeline
{
    private const int DefaultRetentionDays = 7;
    private const int MaxErrorLength = 1024;

    public async Task<Render> RenderAsync(RenderTarget target, CancellationToken cancellationToken)
    {
        var contentHash = ContentHash.Compute(target.ContentKey);
        var now = timeProvider.GetUtcNow();
        var retentionDays = await repository.GetRetentionDaysAsync(cancellationToken);
        var expiresAt = now.AddDays(retentionDays <= 0 ? DefaultRetentionDays : retentionDays);

        var deduped = await TryDedupeAsync(target, contentHash, expiresAt, cancellationToken);
        if (deduped is not null)
        {
            return deduped;
        }

        try
        {
            var rendered = await renderClient.RenderAsync(target.Url, target.Width, target.Height, cancellationToken);
            var filename = RenderFilename.Build(target.Slug, contentHash, now.ToUnixTimeSeconds());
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
        var existing = await repository.FindFirstOkByContentHashAsync(contentHash, cancellationToken);
        if (existing?.ImagePath is not { } imagePath)
        {
            return null;
        }

        var stream = await imageStore.OpenReadAsync(imagePath, cancellationToken);
        if (stream is null)
        {
            return null;
        }

        await stream.DisposeAsync();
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

    private static string Truncate(string value) =>
        value.Length <= MaxErrorLength ? value : value[..MaxErrorLength];
}
