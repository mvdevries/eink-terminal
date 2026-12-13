using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Application.Features.Identity;
using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Application.Features.QuickCycles;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Features.Scheduling;
using EinkTerminal.Application.Options;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEinkTerminalApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<EinkTerminalOptions>(configuration.GetSection(EinkTerminalOptions.SectionName));
        services.Configure<RenderWorkerOptions>(configuration.GetSection(RenderWorkerOptions.SectionName));
        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly, includeInternalTypes: true);

        return services
            .AddIdentityFeatures()
            .AddDevicesFeatures()
            .AddQuickCycleFeatures()
            .AddSchedulingFeatures()
            .AddAppsFeatures()
            .AddRenderingFeatures()
            .AddPlatformFeatures();
    }
}
