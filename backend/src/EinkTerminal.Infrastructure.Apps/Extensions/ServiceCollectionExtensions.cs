using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Apps.Manifest;
using EinkTerminal.Infrastructure.Apps.Options;
using EinkTerminal.Infrastructure.Apps.Packaging;
using EinkTerminal.Infrastructure.Apps.Scripting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Apps.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEinkTerminalInfrastructureApps(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AppsOptions>(configuration.GetSection(AppsOptions.SectionName));
        services.AddSingleton<IPostConfigureOptions<AppsOptions>, ResolveRelativeAppsRoot>();

        services.AddSingleton<AppManifestValidator>();
        services.AddSingleton<IAppPackageStore, AppPackageStore>();
        services.AddScoped<IAppPackageService, AppPackageService>();
        services.AddSingleton<IAppFileProvider, AppFileProvider>();
        services.AddScoped<IDataScriptRunner, JintDataScriptRunner>();
        services.AddHttpClient<IAppDataHttpClient, HttpAppDataClient>();

        return services;
    }
}
