using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.Features.Apps;

public static class AppMapper
{
    public static AppSummary ToSummary(App app, int usedInCount) =>
        new(
            app.Id.Value,
            app.Slug,
            app.Name,
            app.Version,
            app.Status,
            app.LastError,
            app.Views.Count,
            usedInCount,
            app.Views.Select(view => view.Template).Distinct().Order().ToList());

    public static AppDetail ToDetail(App app, IReadOnlyList<UsedInEntry> usedIn, string language)
    {
        var manifest = app.Manifest.RootElement;

        return new AppDetail(
            app.Id.Value,
            app.Slug,
            app.Name,
            app.Version,
            app.Status,
            app.LastError,
            app.Views.Select(view => new AppViewDetail(view.Id.Value, view.Key, view.Name, view.Template, AppManifestSchema.ReadViewPreview(manifest, view.Key))).ToList(),
            AppManifestSchema.ReadFiles(manifest),
            AppManifestSchema.ReadSettings(manifest, language),
            AppManifestSchema.ReadSecrets(manifest, language),
            app.Settings?.RootElement.Clone(),
            app.Secrets.Select(secret => secret.Key).ToList(),
            new AppSourceDetail(app.Source.Type, app.Source.OriginalFileName, app.Source.ImportedAt),
            usedIn,
            AppManifestSchema.ReadDataTtl(manifest));
    }
}
