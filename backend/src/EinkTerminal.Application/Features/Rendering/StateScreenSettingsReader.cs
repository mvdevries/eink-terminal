using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Rendering;

public sealed class StateScreenSettingsReader(DatabaseContext database, ServerTimeZone serverTimeZone)
{
    public async Task<StateScreenSettings> LoadAsync(CancellationToken cancellationToken)
    {
        var settings = await database.SystemSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        var appCount = await database.Apps.CountAsync(cancellationToken);
        return StateScreenSettings.From(settings, appCount, serverTimeZone.Id);
    }
}
