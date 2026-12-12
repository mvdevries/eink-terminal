using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace EinkTerminal.RenderWorker.Rendering;

public sealed class BrowserHealthCheck : IHealthCheck
{
    private readonly IBrowserProvider browserProvider;

    public BrowserHealthCheck(IBrowserProvider browserProvider) => this.browserProvider = browserProvider;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await browserProvider.EnsureBrowserAsync(cancellationToken);
            return HealthCheckResult.Healthy("Chromium is ready.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Chromium is not ready.", exception);
        }
    }
}
