using EinkTerminal.Application.Ports;
using Microsoft.Extensions.Logging;

namespace EinkTerminal.Application.Features.Rendering;

public sealed class RetentionCleaner(
    IRenderRepository repository,
    IImageStore imageStore,
    TimeProvider timeProvider,
    ILogger<RetentionCleaner> logger)
{
    public async Task CleanAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var expired = await repository.ListExpiredAsync(now, cancellationToken);
        if (expired.Count == 0)
        {
            return;
        }

        var imagePaths = expired
            .Where(render => render.ImagePath is not null)
            .Select(render => render.ImagePath!)
            .Distinct()
            .ToList();

        await repository.RemoveRangeAsync(expired, cancellationToken);

        foreach (var imagePath in imagePaths)
        {
            if (!await repository.AnyReferencingImageAsync(imagePath, cancellationToken))
            {
                await imageStore.DeleteAsync(imagePath, cancellationToken);
            }
        }

        logger.LogInformation("Retention removed {Count} expired render events.", expired.Count);
    }
}
