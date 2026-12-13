using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Application.Features.Rendering;

public static class RenderingFeatures
{
    public static IServiceCollection AddRenderingFeatures(this IServiceCollection services)
    {
        services.AddScoped<IRenderPipeline, RenderPipeline>();
        services.AddScoped<SystemViewRenderResolver>();
        services.AddScoped<ViewRenderResolver>();
        services.AddScoped<IRenderCatalog, RenderCatalog>();
        services.AddScoped<RenderPlanner>();
        services.AddScoped<RetentionCleaner>();

        return services;
    }
}
