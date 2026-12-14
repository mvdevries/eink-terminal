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

    public static RenderTarget ToStateTarget(ResolvedView view, Uri stateViewUrl, JsonDocument data, DeviceScreenState state) =>
        new(stateViewUrl, StateContentKeyOf(view, data, state), view.Slug, view.ViewId, null, FullWidth, FullHeight);

    public static string StateContentKeyOf(ResolvedView view, JsonDocument data, DeviceScreenState state) =>
        $"{ContentKeyOf(view, data)}|state:{ContentHash.Compute(state.WithoutMoment().ToJson())}";

    public static CompositionModel ToComposition(ResolvedView view, IInternalViewUrlBuilder urlBuilder, JsonDocument data) =>
        ToComposition(view, urlBuilder, data, null);

    public static CompositionModel ToComposition(
        ResolvedView view,
        IInternalViewUrlBuilder urlBuilder,
        JsonDocument data,
        DeviceScreenState? state)
    {
        var entryUrl = urlBuilder.ForStandaloneAppView(view.Slug, view.Entry, view.ViewId, state);
        var settingsJson = SlideSettingsPayload.Build(view.EffectiveSettings, data, state);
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
