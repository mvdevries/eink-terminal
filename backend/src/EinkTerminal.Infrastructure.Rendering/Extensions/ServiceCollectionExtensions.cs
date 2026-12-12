using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Infrastructure.Rendering.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEinkTerminalInfrastructureRendering(this IServiceCollection services, IConfiguration configuration) => services;
}
