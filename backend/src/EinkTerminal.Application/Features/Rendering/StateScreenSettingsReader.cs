using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Rendering;

public sealed class StateScreenSettingsReader(DatabaseContext database)
{
    public async Task<StateScreenSettings> LoadAsync(CancellationToken cancellationToken)
    {
        var settings = await database.SystemSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        var appCount = await database.Apps.CountAsync(cancellationToken);
        return StateScreenSettings.From(settings, appCount);
    }
}
