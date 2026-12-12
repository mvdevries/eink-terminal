using EinkTerminal.Application.Features.Platform;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Application.Extensions;

public static class HostExtensions
{
    public static async Task SeedEinkTerminalDefaultsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<SystemSettingsSeeder>();
        await seeder.SeedDefaultsAsync(cancellationToken);
    }
}
