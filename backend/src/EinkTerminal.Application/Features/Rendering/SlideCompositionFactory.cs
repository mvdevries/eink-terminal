using System.Text.Json;

namespace EinkTerminal.Application.Features.Rendering;

public static class SlideCompositionFactory
{
    public static CompositionModel ToComposition(
        ResolvedSlide slide,
        IInternalViewUrlBuilder urlBuilder,
        IReadOnlyList<JsonDocument> data)
    {
        var views = new List<CompositionView>(slide.Placements.Count);
        for (var index = 0; index < slide.Placements.Count; index++)
        {
            var placement = slide.Placements[index];
            var settingsJson = SlideSettingsPayload.Build(placement.EffectiveSettings, data[index]);
            var entryUrl = urlBuilder.ForAppView(placement.Slug, placement.Entry, slide.SlideId, placement.Position);
            views.Add(new CompositionView(placement.Position, entryUrl, settingsJson));
        }

        return new CompositionModel(slide.Layout, views);
    }

    public static IReadOnlyList<RenderTarget> ToTargets(ResolvedSlide slide, Uri slideUrl) =>
        slide.Placements
            .Select(placement => ToTarget(placement, slideUrl))
            .ToList();

    private static RenderTarget ToTarget(SlidePlacement placement, Uri slideUrl)
    {
        var settingsHash = SlideSettings.Hash(placement.EffectiveSettings);
        var contentKey = RenderContentKey.For(placement.ViewId, settingsHash, placement.Width, placement.Height);

        return new RenderTarget(
            slideUrl,
            contentKey,
            placement.Slug,
            placement.ViewId,
            placement.SlideViewId,
            placement.Width,
            placement.Height);
    }
}
