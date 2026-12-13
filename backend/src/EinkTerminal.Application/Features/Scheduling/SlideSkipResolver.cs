using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Scheduling;

public sealed class SlideSkipResolver(DatabaseContext context, AppDataService appData)
{
    private const string SkipProperty = "skip";

    public async Task<IReadOnlySet<SlideId>> FindSkippedAsync(
        IReadOnlyCollection<DayPlan> plans,
        bool refreshData,
        CancellationToken cancellationToken)
    {
        var slides = plans.SelectMany(plan => plan.Blocks).SelectMany(block => block.Slides).ToList();
        var viewIds = slides.SelectMany(slide => slide.Views).Select(view => view.ViewId).Distinct().ToList();
        if (viewIds.Count == 0)
        {
            return new HashSet<SlideId>();
        }

        var appOfView = await AppsOfViewsAsync(viewIds, cancellationToken);
        var skippingApps = await SkippingAppsAsync(appOfView.Values.Distinct().ToList(), refreshData, cancellationToken);

        return slides
            .Where(slide => slide.Views.Count > 0
                && slide.Views.All(view => appOfView.TryGetValue(view.ViewId, out var appId) && skippingApps.Contains(appId)))
            .Select(slide => slide.Id)
            .ToHashSet();
    }

    public static bool AsksToSkip(JsonDocument? data) =>
        data is not null
        && data.RootElement.ValueKind == JsonValueKind.Object
        && data.RootElement.TryGetProperty(SkipProperty, out var skip)
        && skip.ValueKind == JsonValueKind.True;

    private async Task<Dictionary<ViewId, AppId>> AppsOfViewsAsync(IReadOnlyList<ViewId> viewIds, CancellationToken cancellationToken)
    {
        var apps = await context.Apps.AsNoTracking().Include(app => app.Views).ToListAsync(cancellationToken);
        return apps
            .SelectMany(app => app.Views.Select(view => (view.Id, app.Id)))
            .Where(pair => viewIds.Contains(pair.Item1))
            .ToDictionary(pair => pair.Item1, pair => pair.Item2);
    }

    private async Task<HashSet<AppId>> SkippingAppsAsync(IReadOnlyList<AppId> appIds, bool refreshData, CancellationToken cancellationToken)
    {
        var skipping = new HashSet<AppId>();
        foreach (var appId in appIds)
        {
            var data = refreshData
                ? await FreshDataAsync(appId, cancellationToken)
                : await appData.GetCachedDataAsync(appId.Value, cancellationToken);
            if (AsksToSkip(data))
            {
                skipping.Add(appId);
            }
        }

        return skipping;
    }

    private async Task<JsonDocument?> FreshDataAsync(AppId appId, CancellationToken cancellationToken)
    {
        var result = await appData.GetDataAsync(appId.Value, cancellationToken);
        return result.IsSuccess ? result.Value : null;
    }
}
