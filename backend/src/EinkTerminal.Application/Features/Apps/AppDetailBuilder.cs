using EinkTerminal.Domain.Apps;
using EinkTerminal.Infrastructure.Database;

namespace EinkTerminal.Application.Features.Apps;

public static class AppDetailBuilder
{
    public static async Task<AppDetail> BuildAsync(App app, DatabaseContext context, string language, CancellationToken cancellationToken)
    {
        var usedIn = await AppUsageQuery.FindAsync(app, context, cancellationToken);
        return AppMapper.ToDetail(app, usedIn, language);
    }
}
