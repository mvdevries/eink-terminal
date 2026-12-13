using System.Text.Json;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public static class ViewCompositionFactory
{
    private const int FullWidth = SlideCompositionHtml.FullWidth;
    private const int FullHeight = SlideCompositionHtml.FullHeight;
    private const int HalfWidth = SlideCompositionHtml.HalfWidth;

    public static RenderTarget ToTarget(ResolvedView view, Uri viewUrl, JsonDocument data) =>
        new(viewUrl, ContentKeyOf(view, data), view.Slug, view.ViewId, null, FullWidth, FullHeight);

    public static CompositionModel ToComposition(ResolvedView view, IInternalViewUrlBuilder urlBuilder, JsonDocument data)
    {
        var entryUrl = urlBuilder.ForStandaloneAppView(view.Slug, view.Entry, view.ViewId);
        var settingsJson = SlideSettingsPayload.Build(view.EffectiveSettings, data);
        var position = IsHalf(view) ? ViewPosition.Left : ViewPosition.Full;
        var layout = IsHalf(view) ? Layout.Split : Layout.Full;
        return new CompositionModel(layout, [new CompositionView(position, entryUrl, settingsJson)]);
    }

    private static string ContentKeyOf(ResolvedView view, JsonDocument data)
    {
        var hash = SlideCompositionFactory.SettingsAndDataHash(view.EffectiveSettings, data);
        return IsHalf(view)
            ? RenderContentKey.ForComposite([new RenderContentPart(view.ViewId, hash, HalfWidth, FullHeight)], FullWidth, FullHeight)
            : RenderContentKey.For(view.ViewId, hash, FullWidth, FullHeight);
    }

    private static bool IsHalf(ResolvedView view) => view.Template == Template.Half;
}
