using EinkTerminal.Domain.Platform;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Platform;

public sealed class SystemSettingsSeeder(DatabaseContext database)
{
    public async Task SeedDefaultsAsync(CancellationToken cancellationToken = default)
    {
        if (await database.SystemSettings.AnyAsync(cancellationToken))
        {
            return;
        }

        database.SystemSettings.Add(SystemSettings.CreateDefault());
        await database.SaveChangesAsync(cancellationToken);
    }
}
