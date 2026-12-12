using EinkTerminal.Domain.Apps;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public static class AppUsageQuery
{
    public static async Task<IReadOnlyDictionary<AppId, int>> CountPlacementsAsync(
        IReadOnlyList<App> apps,
        DatabaseContext context,
        CancellationToken cancellationToken)
    {
        var placedViewIds = await context.DayPlans
            .SelectMany(dayPlan => dayPlan.Blocks)
            .SelectMany(block => block.Slides)
            .SelectMany(slide => slide.Views)
            .Select(slideView => slideView.ViewId)
            .ToListAsync(cancellationToken);

        return CountPlacements(apps, placedViewIds);
    }

    public static IReadOnlyDictionary<AppId, int> CountPlacements(IReadOnlyList<App> apps, IEnumerable<ViewId> placedViewIds)
    {
        var placementsPerView = placedViewIds
            .GroupBy(viewId => viewId)
            .ToDictionary(group => group.Key, group => group.Count());

        return apps.ToDictionary(
            app => app.Id,
            app => app.Views.Sum(view => placementsPerView.GetValueOrDefault(view.Id)));
    }

    public static async Task<IReadOnlyList<UsedInEntry>> FindAsync(App app, DatabaseContext context, CancellationToken cancellationToken)
    {
        if (app.Views.Count == 0)
        {
            return [];
        }

        var keyByView = app.Views.ToDictionary(view => view.Id, view => view.Key);

        var dayPlans = await context.DayPlans
            .Include(dayPlan => dayPlan.Blocks)
            .ThenInclude(block => block.Slides)
            .ThenInclude(slide => slide.Views)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var entries = new List<UsedInEntry>();

        foreach (var dayPlan in dayPlans)
        {
            foreach (var block in dayPlan.Blocks)
            {
                foreach (var slide in block.Slides)
                {
                    foreach (var slideView in slide.Views)
                    {
                        if (keyByView.TryGetValue(slideView.ViewId, out var viewKey))
                        {
                            entries.Add(new UsedInEntry(
                                dayPlan.Id.Value,
                                dayPlan.Name,
                                block.Id.Value,
                                slide.Id.Value,
                                viewKey));
                        }
                    }
                }
            }
        }

        return entries;
    }
}
