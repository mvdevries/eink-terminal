using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public sealed class DeleteAppHandler(DatabaseContext context, IAppPackageService packageService)
{
    public async Task<Result> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var appId = new AppId(id);

        var app = await context.Apps
            .Include(candidate => candidate.Views)
            .FirstOrDefaultAsync(candidate => candidate.Id == appId, cancellationToken);

        if (app is null)
        {
            return AppErrors.NotFound(id);
        }

        var usedIn = await AppUsageQuery.FindAsync(app, context, cancellationToken);

        if (usedIn.Count > 0 || await AppUsageQuery.IsChosenAsStateScreenAsync(app, context, cancellationToken))
        {
            return AppErrors.InUse();
        }

        context.Apps.Remove(app);
        await context.SaveChangesAsync(cancellationToken);
        await packageService.DeleteAsync(app.Slug, cancellationToken);

        return Result.Success();
    }
}
