using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Ports;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class StandaloneViewSource(
    DatabaseContext context,
    ISlideDataSource dataSource,
    AppDataService appData,
    IDisplayLanguageSource displayLanguage) : IStandaloneViewSource
{
    public async Task<StandaloneView?> ResolveAsync(ViewId viewId, bool refreshData, CancellationToken cancellationToken)
    {
        var app = await FindAppOfViewAsync(viewId, cancellationToken);
        var view = app?.Views.FirstOrDefault(candidate => candidate.Id == viewId);
        if (app is null || view is null)
        {
            return null;
        }

        var locale = await displayLanguage.GetAsync(cancellationToken);
        var resolved = new ResolvedView(view.Id, app.Id, app.Slug, view.Entry, view.Template, EffectiveSettingsOf(app, locale));
        var data = await LoadDataAsync(app.Id, refreshData, cancellationToken);
        return new StandaloneView(resolved, data);
    }

    private static JsonDocument EffectiveSettingsOf(App app, string locale)
    {
        var schema = AppManifestSchema.ReadSettings(app.Manifest.RootElement);
        return SlideSettings.Effective(app.Settings?.RootElement, null, schema, locale);
    }

    private async Task<JsonDocument> LoadDataAsync(AppId appId, bool refreshData, CancellationToken cancellationToken)
    {
        if (!refreshData && await appData.GetCachedDataAsync(appId.Value, cancellationToken) is { } cached)
        {
            return cached;
        }

        return await dataSource.GetDataAsync(appId, cancellationToken);
    }

    private Task<App?> FindAppOfViewAsync(ViewId viewId, CancellationToken cancellationToken) =>
        context.Apps
            .AsNoTracking()
            .Include(app => app.Views)
            .FirstOrDefaultAsync(app => app.Views.Any(view => view.Id == viewId), cancellationToken);
}
