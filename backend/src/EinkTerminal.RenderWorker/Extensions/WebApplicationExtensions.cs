using EinkTerminal.RenderWorker.Endpoints;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace EinkTerminal.RenderWorker.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseRenderWorker(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });
        app.MapRenderEndpoint();
        return app;
    }
}
