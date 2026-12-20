using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Ports;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class SlideResolver(DatabaseContext context, IDisplayLanguageSource displayLanguage)
{
    public async Task<ResolvedSlide?> ResolveAsync(SlideId slideId, CancellationToken cancellationToken)
    {
        var slide = await FindSlideAsync(slideId, cancellationToken);
        return slide is null ? null : await ResolveAsync(slide, cancellationToken);
    }

    public async Task<ResolvedSlide> ResolveAsync(Slide slide, CancellationToken cancellationToken)
    {
        var viewIds = slide.Views.Select(view => view.ViewId).ToList();
        var apps = await LoadAppsAsync(viewIds, cancellationToken);
        var locale = await displayLanguage.GetAsync(cancellationToken);

        var placements = new List<SlidePlacement>();
        foreach (var view in slide.Views)
        {
            var placement = BuildPlacement(view, apps, locale);
            if (placement is not null)
            {
                placements.Add(placement);
            }
        }

        return new ResolvedSlide(slide.Id, slide.Layout, placements);
    }

    private static SlidePlacement? BuildPlacement(SlideView view, IReadOnlyList<App> apps, string locale)
    {
        var app = apps.FirstOrDefault(candidate => candidate.Views.Any(appView => appView.Id == view.ViewId));
        var appView = app?.Views.FirstOrDefault(appView => appView.Id == view.ViewId);
        if (app is null || appView is null)
        {
            return null;
        }

        var schema = AppManifestSchema.ReadSettings(app.Manifest.RootElement);
        var effective = SlideSettings.Effective(app.Settings?.RootElement, view.Settings?.RootElement, schema, locale);
        var (width, height) = SizeFor(appView.Template);

        return new SlidePlacement(
            view.Id,
            view.Position,
            view.ViewId,
            app.Id,
            app.Slug,
            appView.Entry,
            effective,
            width,
            height);
    }

    private async Task<IReadOnlyList<App>> LoadAppsAsync(IReadOnlyList<ViewId> viewIds, CancellationToken cancellationToken)
    {
        if (viewIds.Count == 0)
        {
            return [];
        }

        return await context.Apps
            .AsNoTracking()
            .Include(app => app.Views)
            .Where(app => app.Views.Any(view => viewIds.Contains(view.Id)))
            .ToListAsync(cancellationToken);
    }

    private async Task<Slide?> FindSlideAsync(SlideId slideId, CancellationToken cancellationToken)
    {
        var plans = await context.DayPlans.AsNoTracking().ToListAsync(cancellationToken);
        return plans
            .SelectMany(plan => plan.Blocks)
            .SelectMany(block => block.Slides)
            .FirstOrDefault(slide => slide.Id == slideId);
    }

    private static (int Width, int Height) SizeFor(Template template) => template switch
    {
        Template.Half => (SlideCompositionHtml.HalfWidth, SlideCompositionHtml.FullHeight),
        _ => (SlideCompositionHtml.FullWidth, SlideCompositionHtml.FullHeight),
    };
}
