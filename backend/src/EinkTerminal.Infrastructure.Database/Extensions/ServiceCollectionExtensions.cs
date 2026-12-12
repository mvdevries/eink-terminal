using EntityFramework.Exceptions.PostgreSQL;
using EinkTerminal.Infrastructure.Database.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EinkTerminal.Infrastructure.Database.Extensions;

public static class ServiceCollectionExtensions
{
    public const string ConnectionName = "Postgres";

    public static IServiceCollection AddEinkTerminalInfrastructureDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<AuditingInterceptor>();
        services.AddDbContext<DatabaseContext>((serviceProvider, options) => options
            .UseNpgsql(configuration.GetConnectionString(ConnectionName)
                ?? throw new InvalidOperationException($"Connection string '{ConnectionName}' is not configured."))
            .UseExceptionProcessor()
            .AddInterceptors(serviceProvider.GetRequiredService<AuditingInterceptor>()));

        return services;
    }

    public static async Task MigrateEinkTerminalDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        await context.Database.MigrateAsync(cancellationToken);
    }
}
