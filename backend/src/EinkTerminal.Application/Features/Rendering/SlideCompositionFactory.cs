using System.Text.Json;
using EinkTerminal.Domain.Scheduling;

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
        ToTargets(slide, slideUrl, []);

    public static IReadOnlyList<RenderTarget> ToTargets(ResolvedSlide slide, Uri slideUrl, IReadOnlyList<JsonDocument> data) =>
        slide.Layout == Layout.Split
            ? [ToSplitTarget(slide, slideUrl, data)]
            : slide.Placements
                .Select((placement, index) => ToTarget(placement, slideUrl, DataAt(data, index)))
                .ToList();

    private static JsonDocument? DataAt(IReadOnlyList<JsonDocument> data, int index) =>
        index < data.Count ? data[index] : null;

    public static string SettingsAndDataHash(JsonDocument settings, JsonDocument? data)
    {
        var settingsHash = SlideSettings.Hash(settings);
        return data is null ? settingsHash : $"{settingsHash}:{ContentHash.Compute(data.RootElement.GetRawText())}";
    }

    private static string ContentHashOf(SlidePlacement placement, JsonDocument? data) =>
        SettingsAndDataHash(placement.EffectiveSettings, data);

    private static RenderTarget ToSplitTarget(ResolvedSlide slide, Uri slideUrl, IReadOnlyList<JsonDocument> data)
    {
        var ordered = slide.Placements
            .Select((placement, index) => (placement, data: DataAt(data, index)))
            .OrderBy(entry => entry.placement.Position)
            .ToList();
        var parts = ordered
            .Select(entry => new RenderContentPart(
                entry.placement.ViewId,
                ContentHashOf(entry.placement, entry.data),
                entry.placement.Width,
                entry.placement.Height))
            .ToList();
        var contentKey = RenderContentKey.ForComposite(parts, SlideCompositionHtml.FullWidth, SlideCompositionHtml.FullHeight);
        var primary = ordered[0].placement;

        return new RenderTarget(
            slideUrl,
            contentKey,
            primary.Slug,
            primary.ViewId,
            primary.SlideViewId,
            SlideCompositionHtml.FullWidth,
            SlideCompositionHtml.FullHeight);
    }

    private static RenderTarget ToTarget(SlidePlacement placement, Uri slideUrl, JsonDocument? data)
    {
        var contentKey = RenderContentKey.For(placement.ViewId, ContentHashOf(placement, data), placement.Width, placement.Height);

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
