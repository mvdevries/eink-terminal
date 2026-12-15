using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Application.Features.Apps;

public static class AppsFeatures
{
    public static IServiceCollection AddAppsFeatures(this IServiceCollection services)
    {
        services.AddScoped<ImportAppHandler>();
        services.AddScoped<GetAppsHandler>();
        services.AddScoped<GetAppHandler>();
        services.AddScoped<GetShowcaseHandler>();
        services.AddScoped<UpdateAppSettingsHandler>();
        services.AddScoped<UpdateAppSecretsHandler>();
        services.AddScoped<RevealAppSecretsHandler>();
        services.AddScoped<DeleteAppHandler>();
        services.AddScoped<AppDataService>();

        return services;
    }
}
