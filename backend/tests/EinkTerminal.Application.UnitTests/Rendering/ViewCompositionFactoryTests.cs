using System.Text.Json;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class ViewCompositionFactoryTests
{
    private static readonly Uri ViewUrl = new("http://localhost/internal/render/views/1");

    [Test]
    public async Task given_a_full_view_when_building_its_target_then_it_renders_full_screen_without_a_slide_placement()
    {
        var standalone = StandaloneViews.Full();

        var target = ViewCompositionFactory.ToTarget(standalone.View, ViewUrl, standalone.Data);

        await Assert.That(target.Url).IsEqualTo(ViewUrl);
        await Assert.That(target.ViewId).IsEqualTo(standalone.View.ViewId);
        await Assert.That(target.SlideViewId).IsNull();
        await Assert.That(target.Slug).IsEqualTo("weather");
        await Assert.That(target.Width).IsEqualTo(800);
        await Assert.That(target.Height).IsEqualTo(480);
    }

    [Test]
    public async Task given_a_full_view_when_building_its_target_then_the_key_matches_a_full_slide_placement_with_the_same_settings_and_data()
    {
        var standalone = StandaloneViews.Full();
        var hash = SlideCompositionFactory.SettingsAndDataHash(standalone.View.EffectiveSettings, standalone.Data);

        var target = ViewCompositionFactory.ToTarget(standalone.View, ViewUrl, standalone.Data);

        await Assert.That(target.ContentKey).IsEqualTo(RenderContentKey.For(standalone.View.ViewId, hash, 800, 480));
    }

    [Test]
    public async Task given_the_same_view_with_other_data_when_building_its_target_then_the_key_differs()
    {
        var standalone = StandaloneViews.Full();

        var first = ViewCompositionFactory.ToTarget(standalone.View, ViewUrl, JsonDocument.Parse("{\"temperature\":12}"));
        var second = ViewCompositionFactory.ToTarget(standalone.View, ViewUrl, JsonDocument.Parse("{\"temperature\":13}"));

        await Assert.That(second.ContentKey).IsNotEqualTo(first.ContentKey);
    }

    [Test]
    public async Task given_a_half_view_when_building_its_target_then_it_renders_as_a_single_left_pane_on_a_full_screen()
    {
        var standalone = StandaloneViews.Half();
        var full = StandaloneViews.Create(Template.Full, "agenda", "{}");

        var target = ViewCompositionFactory.ToTarget(standalone.View, ViewUrl, standalone.Data);
        var fullTarget = ViewCompositionFactory.ToTarget(full.View with { ViewId = standalone.View.ViewId }, ViewUrl, full.Data);

        await Assert.That(target.Width).IsEqualTo(800);
        await Assert.That(target.Height).IsEqualTo(480);
        await Assert.That(target.ContentKey).IsNotEqualTo(fullTarget.ContentKey);
    }

    [Test]
    public async Task given_a_full_view_when_composing_then_it_has_one_full_pane_with_the_settings_and_data()
    {
        var standalone = StandaloneViews.Full();

        var model = ViewCompositionFactory.ToComposition(standalone.View, new FakeInternalViewUrlBuilder(), standalone.Data);

        await Assert.That(model.Layout).IsEqualTo(Layout.Full);
        await Assert.That(model.Views.Count).IsEqualTo(1);
        await Assert.That(model.Views[0].Position).IsEqualTo(ViewPosition.Full);
        await Assert.That(model.Views[0].EntryUrl.ToString()).EndsWith($"?view={standalone.View.ViewId.Value}");
        await Assert.That(model.Views[0].SettingsJson).IsEqualTo(SlideSettingsPayload.Build(standalone.View.EffectiveSettings, standalone.Data));
    }

    [Test]
    public async Task given_a_half_view_when_composing_then_it_has_one_left_pane_in_a_split_layout()
    {
        var standalone = StandaloneViews.Half();

        var model = ViewCompositionFactory.ToComposition(standalone.View, new FakeInternalViewUrlBuilder(), standalone.Data);

        await Assert.That(model.Layout).IsEqualTo(Layout.Split);
        await Assert.That(model.Views.Count).IsEqualTo(1);
        await Assert.That(model.Views[0].Position).IsEqualTo(ViewPosition.Left);
    }
}
