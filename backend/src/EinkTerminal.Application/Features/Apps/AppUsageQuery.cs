using EinkTerminal.Domain.Apps;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public static class AppUsageQuery
{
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
