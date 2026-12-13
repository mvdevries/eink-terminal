using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Platform;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Platform;

public sealed class ManageSystemSettings(DatabaseContext database)
{
    public async Task<SystemSettings> GetAsync(CancellationToken cancellationToken)
    {
        var settings = await database.SystemSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        return settings ?? SystemSettings.CreateDefault();
    }

    public async Task<Result<SystemSettings>> UpdateAsync(
        int refreshMinSeconds,
        int refreshMaxSeconds,
        int retentionDays,
        string idleMessage,
        string timeZone,
        CancellationToken cancellationToken)
    {
        var settings = await database.SystemSettings.FirstOrDefaultAsync(cancellationToken);
        if (settings is null)
        {
            settings = SystemSettings.CreateDefault();
            database.SystemSettings.Add(settings);
        }

        var update = settings.Update(refreshMinSeconds, refreshMaxSeconds, retentionDays, idleMessage, timeZone);
        if (update.IsFailure)
        {
            return update.Error;
        }

        await database.SaveChangesAsync(cancellationToken);
        return settings;
    }
}
