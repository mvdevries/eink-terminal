using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace EinkTerminal.Api.IntegrationTests.Fixtures;

public sealed class DeviceStatesApi : EinkTerminalApi
{
    protected override void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);
        services.RemoveAll<IDeviceDisplayResolver>();
        services.AddScoped<IDeviceDisplayResolver, DeviceDisplayResolver>();
        var background = services
            .Where(descriptor => descriptor.ServiceType == typeof(IHostedService)
                && (descriptor.ImplementationType == typeof(PlannerService) || descriptor.ImplementationType == typeof(RetentionService)))
            .ToList();
        foreach (var descriptor in background)
        {
            services.Remove(descriptor);
        }
    }
}
