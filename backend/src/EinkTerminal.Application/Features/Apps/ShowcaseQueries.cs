using EinkTerminal.Domain.Apps;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public sealed record ShowcaseItem(Guid AppId, Guid ViewId, string Slug, string Preview);

public sealed class GetShowcaseHandler(DatabaseContext context, IAppFileProvider fileProvider)
{
    public const int MaxItems = 5;

    public async Task<IReadOnlyList<ShowcaseItem>> HandleAsync(CancellationToken cancellationToken)
    {
        var apps = await context.Apps
            .Include(app => app.Views)
            .AsNoTracking()
            .Where(app => app.Status == AppStatus.Ok)
            .OrderBy(app => app.Name)
            .ToListAsync(cancellationToken);

        return SelectShowcase(apps, item => fileProvider.Resolve(item.Slug, item.Preview) is not null);
    }

    public static IReadOnlyList<ShowcaseItem> SelectShowcase(IEnumerable<App> apps, Func<ShowcaseItem, bool> previewExists) =>
        apps.Select(app => FirstPreviewOf(app, previewExists)).OfType<ShowcaseItem>().Take(MaxItems).ToList();

    public static ShowcaseItem? FirstPreviewOf(App app, Func<ShowcaseItem, bool> previewExists)
    {
        var manifest = app.Manifest.RootElement;
        return app.Views
            .OrderBy(view => view.Template == Template.Full ? 0 : 1)
            .Select(view => (View: view, Preview: AppManifestSchema.ReadViewPreview(manifest, view.Key)))
            .Where(candidate => candidate.Preview is not null)
            .Select(candidate => new ShowcaseItem(app.Id.Value, candidate.View.Id.Value, app.Slug, candidate.Preview!))
            .FirstOrDefault(previewExists);
    }
}
