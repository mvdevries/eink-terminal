using Microsoft.Playwright;

namespace EinkTerminal.RenderWorker.Rendering;

public interface IBrowserProvider : IAsyncDisposable
{
    bool IsReady { get; }

    ValueTask<IBrowser> EnsureBrowserAsync(CancellationToken cancellationToken);
}
