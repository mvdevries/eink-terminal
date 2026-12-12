using System.Text.Json;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SlideCompositionFactoryTests
{
    private static readonly Uri SlideUrl = new("http://localhost/internal/render/slides/1", UriKind.Absolute);

    [Test]
    public async Task Given_a_full_slide_when_building_targets_then_one_target_carries_the_placement_details()
    {
        var placement = FullPlacement("{\"color\":\"blue\"}");
        var slide = new ResolvedSlide(SlideId.New(), Layout.Full, [placement]);

        var targets = SlideCompositionFactory.ToTargets(slide, SlideUrl);

        await Assert.That(targets.Count).IsEqualTo(1);
        await Assert.That(targets[0].Url).IsEqualTo(SlideUrl);
        await Assert.That(targets[0].Slug).IsEqualTo(placement.Slug);
        await Assert.That(targets[0].ViewId).IsEqualTo(placement.ViewId);
        await Assert.That(targets[0].SlideViewId).IsEqualTo(placement.SlideViewId);
        await Assert.That(targets[0].Width).IsEqualTo(800);
        await Assert.That(targets[0].Height).IsEqualTo(480);
    }

    [Test]
    public async Task Given_a_placement_when_building_targets_then_the_content_key_follows_view_settings_and_size()
    {
        var placement = FullPlacement("{\"color\":\"blue\"}");
        var slide = new ResolvedSlide(SlideId.New(), Layout.Full, [placement]);
        var expected = RenderContentKey.For(
            placement.ViewId,
            SlideSettings.Hash(placement.EffectiveSettings),
            placement.Width,
            placement.Height);

        var targets = SlideCompositionFactory.ToTargets(slide, SlideUrl);

        await Assert.That(targets[0].ContentKey).IsEqualTo(expected);
    }

    [Test]
    public async Task Given_a_full_slide_when_building_a_composition_then_the_entry_url_and_payload_are_set()
    {
        var placement = FullPlacement("{\"color\":\"blue\"}");
        var slide = new ResolvedSlide(SlideId.New(), Layout.Full, [placement]);
        var data = new List<JsonDocument> { JsonDocument.Parse("{\"temp\":21}") };

        var composition = SlideCompositionFactory.ToComposition(slide, new FakeInternalViewUrlBuilder(), data);

        await Assert.That(composition.Layout).IsEqualTo(Layout.Full);
        await Assert.That(composition.Views.Count).IsEqualTo(1);
        await Assert.That(composition.Views[0].EntryUrl.ToString())
            .IsEqualTo($"http://localhost/internal/apps/weather/index.html?slide={slide.SlideId.Value}&position=Full");
        await Assert.That(composition.Views[0].SettingsJson.Contains("\"settings\"", StringComparison.Ordinal)).IsTrue();
        await Assert.That(composition.Views[0].SettingsJson.Contains("\"data\"", StringComparison.Ordinal)).IsTrue();
        await Assert.That(composition.Views[0].SettingsJson.Contains("\"temp\":21", StringComparison.Ordinal)).IsTrue();
    }

    private static SlidePlacement FullPlacement(string settingsJson) => new(
        SlideViewId.New(),
        ViewPosition.Full,
        ViewId.New(),
        AppId.New(),
        "weather",
        "index.html",
        JsonDocument.Parse(settingsJson),
        800,
        480);
}
