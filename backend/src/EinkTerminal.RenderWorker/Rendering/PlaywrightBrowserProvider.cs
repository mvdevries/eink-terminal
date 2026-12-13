using Microsoft.Playwright;

namespace EinkTerminal.RenderWorker.Rendering;

public sealed class PlaywrightBrowserProvider : IBrowserProvider
{
    private readonly SemaphoreSlim gate = new(1, 1);
    private IPlaywright? playwright;
    private IBrowser? browser;

    public bool IsReady => browser is { IsConnected: true };

    public async ValueTask<IBrowser> EnsureBrowserAsync(CancellationToken cancellationToken)
    {
        if (browser is { IsConnected: true } connected)
        {
            return connected;
        }

        await gate.WaitAsync(cancellationToken);
        try
        {
            if (browser is { IsConnected: true } existing)
            {
                return existing;
            }

            playwright ??= await Playwright.CreateAsync();
            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true,
                Args = new[] { "--disable-gpu", "--no-sandbox", "--font-render-hinting=full" }
            });

            return browser;
        }
        finally
        {
            gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (browser is not null)
        {
            await browser.DisposeAsync();
        }

        playwright?.Dispose();
        gate.Dispose();
    }
}
