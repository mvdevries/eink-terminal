using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Options;
using EinkTerminal.Application.Ports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Rendering.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEinkTerminalInfrastructureRendering(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RenderBackgroundOptions>(configuration.GetSection(RenderBackgroundOptions.SectionName));

        services.AddScoped<IRenderRepository, EfRenderRepository>();
        services.AddScoped<IRenderLabels, EfRenderLabels>();
        services.AddScoped<IScreenNumbers, EfScreenNumbers>();
        services.AddSingleton<IImageStore, FileSystemImageStore>();
        services.AddSingleton<IInternalViewUrlBuilder, InternalViewUrlBuilder>();
        services.AddScoped<SlideResolver>();
        services.AddScoped<ISlideDataSource, AppSlideDataSource>();
        services.AddScoped<IRenderPlan, RenderPlan>();
        services.AddScoped<ISlideComposer, SlideComposer>();
        services.AddScoped<IStandaloneViewSource, StandaloneViewSource>();
        services.TryAddSingleton<IRenderPlan, EmptyRenderPlan>();
        services.TryAddSingleton<ISlideComposer, EmptySlideComposer>();

        services.AddHttpClient<IRenderClient, RenderClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<RenderWorkerOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
        });

        services.AddHostedService<PlannerService>();
        services.AddHostedService<RetentionService>();

        return services;
    }
}
