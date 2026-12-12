using EinkTerminal.Domain.Platform;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Platform;

public sealed class SystemSettingsProvider(DatabaseContext database)
{
    public async Task<SystemSettings?> GetAsync(CancellationToken cancellationToken = default) =>
        await database.SystemSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
}
