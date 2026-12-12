using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Infrastructure.Apps.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEinkTerminalInfrastructureApps(this IServiceCollection services, IConfiguration configuration) => services;
}
