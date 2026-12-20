using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public sealed class GetAppsHandler(DatabaseContext context)
{
    public async Task<IReadOnlyList<AppSummary>> HandleAsync(CancellationToken cancellationToken)
    {
        var apps = await context.Apps
            .Include(app => app.Views)
            .AsNoTracking()
            .OrderBy(app => app.Name)
            .ToListAsync(cancellationToken);

        var usedInCounts = await AppUsageQuery.CountPlacementsAsync(apps, context, cancellationToken);

        return apps.Select(app => AppMapper.ToSummary(app, usedInCounts[app.Id])).ToList();
    }
}

public sealed class GetAppHandler(DatabaseContext context, IDisplayLanguageSource displayLanguage)
{
    public async Task<Result<AppDetail>> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var appId = new Domain.Apps.AppId(id);

        var app = await context.Apps
            .Include(candidate => candidate.Views)
            .Include(candidate => candidate.Secrets)
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Id == appId, cancellationToken);

        if (app is null)
        {
            return AppErrors.NotFound(id);
        }

        return await AppDetailBuilder.BuildAsync(app, context, await displayLanguage.GetAsync(cancellationToken), cancellationToken);
    }
}
