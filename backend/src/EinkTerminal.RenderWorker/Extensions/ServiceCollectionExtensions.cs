using EinkTerminal.RenderWorker.Rendering;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace EinkTerminal.RenderWorker.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRenderWorker(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddProblemDetails();
        services.Configure<RenderWorkerOptions>(configuration.GetSection(RenderWorkerOptions.SectionName));
        services.AddSingleton<IBrowserProvider, PlaywrightBrowserProvider>();
        services.AddSingleton<IScreenshotRenderer, PlaywrightScreenshotRenderer>();
        services.AddScoped<RenderService>();

        services.AddHealthChecks()
            .AddCheck<BrowserHealthCheck>("chromium", tags: new[] { "ready" });

        var telemetry = services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("renderworker"))
            .WithTracing(tracing => tracing.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation())
            .WithMetrics(metrics => metrics.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddRuntimeInstrumentation());

        if (!string.IsNullOrWhiteSpace(configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
        {
            telemetry.UseOtlpExporter();
        }

        return services;
    }

    public static ILoggingBuilder AddRenderWorkerLogging(this ILoggingBuilder logging) =>
        logging.AddOpenTelemetry(options =>
        {
            options.IncludeFormattedMessage = true;
            options.IncludeScopes = true;
        });
}
