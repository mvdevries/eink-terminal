using EinkTerminal.RenderWorker.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.Playwright;

namespace EinkTerminal.RenderWorker.Rendering;

public sealed class PlaywrightScreenshotRenderer : IScreenshotRenderer
{
    private readonly IBrowserProvider browserProvider;
    private readonly RenderWorkerOptions options;

    public PlaywrightScreenshotRenderer(IBrowserProvider browserProvider, IOptions<RenderWorkerOptions> options)
    {
        this.browserProvider = browserProvider;
        this.options = options.Value;
    }

    public async Task<byte[]> CaptureAsync(RenderRequest request, CancellationToken cancellationToken)
    {
        var browser = await browserProvider.EnsureBrowserAsync(cancellationToken);

        await using var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = request.Width, Height = request.Height },
            DeviceScaleFactor = 1
        });

        var page = await context.NewPageAsync();

        if (options.BlockExternalRequests)
        {
            await BlockExternalRequestsAsync(page, request.Url);
        }

        await page.GotoAsync(request.Url, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle,
            Timeout = options.NavigationTimeoutMs
        });

        return await page.ScreenshotAsync(new PageScreenshotOptions { Type = ScreenshotType.Png });
    }

    private static async Task BlockExternalRequestsAsync(IPage page, string navigationUrl)
    {
        var allowedAuthority = new Uri(navigationUrl).Authority;

        await page.RouteAsync("**/*", async route =>
        {
            if (IsAllowed(route.Request.Url, allowedAuthority))
            {
                await route.ContinueAsync();
            }
            else
            {
                await route.AbortAsync();
            }
        });
    }

    private static bool IsAllowed(string requestUrl, string allowedAuthority)
    {
        if (!Uri.TryCreate(requestUrl, UriKind.Absolute, out var uri))
        {
            return false;
        }

        if (uri.Scheme is "data" or "blob" or "about")
        {
            return true;
        }

        return string.Equals(uri.Authority, allowedAuthority, StringComparison.OrdinalIgnoreCase);
    }
}
