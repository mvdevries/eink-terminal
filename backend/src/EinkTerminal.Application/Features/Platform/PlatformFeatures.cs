using EinkTerminal.Application.Ports;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Application.Features.Platform;

public static class PlatformFeatures
{
    public static IServiceCollection AddPlatformFeatures(this IServiceCollection services)
    {
        services.AddScoped<SystemSettingsProvider>();
        services.AddScoped<IDisplayLanguageSource, DisplayLanguageProvider>();
        services.AddScoped<SystemSettingsSeeder>();
        services.AddScoped<ManageSystemSettings>();
        services.AddSingleton<ServerTimeZone>();

        return services;
    }
}
