using EinkTerminal.RenderWorker.Endpoints;

namespace EinkTerminal.RenderWorker.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseRenderWorker(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.MapHealthChecks("/health/live");
        app.MapHealthChecks("/health/ready");
        app.MapRenderEndpoint();
        return app;
    }
}
