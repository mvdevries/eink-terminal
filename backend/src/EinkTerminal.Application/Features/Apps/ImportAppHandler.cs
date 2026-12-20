using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public sealed class ImportAppHandler(
    DatabaseContext context,
    IAppPackageService packageService,
    IDisplayLanguageSource displayLanguage,
    TimeProvider timeProvider)
{
    public async Task<Result<AppDetail>> HandleAsync(Stream package, string fileName, CancellationToken cancellationToken)
    {
        var stage = await packageService.StageAsync(package, cancellationToken);

        if (!stage.ManifestReadable || stage.Slug is null)
        {
            return stage.ValidationError ?? AppErrors.ManifestMissing();
        }

        var source = new AppSource(SourceType.Zip, fileName, timeProvider.GetUtcNow());
        var app = await LoadBySlugAsync(stage.Slug, cancellationToken);
        var viewIdsBefore = ViewIdsOf(app);

        app = stage.ValidationError is not null
            ? ApplyBroken(app, stage, source)
            : ApplyOk(app, stage, source);
        AppDisplayNames.Apply(app, await displayLanguage.GetAsync(cancellationToken));

        await ClearRemovedScreenViewsAsync(viewIdsBefore.Except(ViewIdsOf(app)).ToList(), cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return await AppDetailBuilder.BuildAsync(app, context, await displayLanguage.GetAsync(cancellationToken), cancellationToken);
    }

    private App ApplyBroken(App? existing, AppStageResult stage, AppSource source)
    {
        var error = stage.ValidationError!.Message;

        if (existing is null)
        {
            var broken = App.CreateBroken(stage.Slug!, stage.Path ?? stage.Slug!, stage.RawManifest!, source, error);
            context.Apps.Add(broken);
            return broken;
        }

        existing.MarkBroken(stage.RawManifest!, error);
        return existing;
    }

    private App ApplyOk(App? existing, AppStageResult stage, AppSource source)
    {
        var model = stage.Manifest!;
        var views = model.Views.Select(view => View.Create(view.Key, view.Name, view.Template, view.Entry)).ToList();

        if (existing is null)
        {
            var app = App.CreateOk(model.Slug, model.Name, model.Version, stage.Path!, stage.RawManifest!, source);
            app.ReplaceViews(views);
            context.Apps.Add(app);
            return app;
        }

        existing.MarkOk(model.Name, model.Version, stage.RawManifest!);
        existing.SyncViews(views);
        existing.PruneSecrets(model.SecretsSchema.Select(field => field.Key).ToHashSet());
        existing.SetSettings(AppSettingsJson.Prune(existing.Settings, model.SettingsSchema));
        return existing;
    }

    private static IReadOnlyList<ViewId> ViewIdsOf(App? app) =>
        app?.Views.Select(view => view.Id).ToList() ?? [];

    private async Task ClearRemovedScreenViewsAsync(IReadOnlyList<ViewId> removedViewIds, CancellationToken cancellationToken)
    {
        if (removedViewIds.Count == 0)
        {
            return;
        }

        var settings = await context.SystemSettings.FirstOrDefaultAsync(cancellationToken);
        settings?.ClearScreenViews(removedViewIds);
    }

    private Task<App?> LoadBySlugAsync(string slug, CancellationToken cancellationToken) =>
        context.Apps
            .Include(app => app.Views)
            .Include(app => app.Secrets)
            .FirstOrDefaultAsync(app => app.Slug == slug, cancellationToken);
}
