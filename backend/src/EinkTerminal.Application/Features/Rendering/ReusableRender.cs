using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Application.Features.Rendering;

public static class ReusableRender
{
    public static async Task<Render?> FindAsync(
        IRenderRepository repository,
        IImageStore imageStore,
        string contentHash,
        CancellationToken cancellationToken)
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
        return existing;
    }
}
