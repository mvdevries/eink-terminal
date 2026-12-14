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
    [DisplayName("given a full slide when building targets then one target carries the placement details")]
    public async Task GivenAFullSlideWhenBuildingTargetsThenOneTargetCarriesThePlacementDetails()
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
    [DisplayName("given a placement when building targets then the content key follows view settings and size")]
    public async Task GivenAPlacementWhenBuildingTargetsThenTheContentKeyFollowsViewSettingsAndSize()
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
    [DisplayName("given a full slide when building a composition then the entry url and payload are set")]
    public async Task GivenAFullSlideWhenBuildingACompositionThenTheEntryUrlAndPayloadAreSet()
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

    [Test]
    [DisplayName("given a split slide when building targets then one full composite target carries the left placement")]
    public async Task GivenASplitSlideWhenBuildingTargetsThenOneFullCompositeTargetCarriesTheLeftPlacement()
    {
        var left = HalfPlacement(ViewPosition.Left, "left", "{\"color\":\"blue\"}");
        var right = HalfPlacement(ViewPosition.Right, "right", "{\"color\":\"red\"}");
        var slide = new ResolvedSlide(SlideId.New(), Layout.Split, [right, left]);

        var targets = SlideCompositionFactory.ToTargets(slide, SlideUrl);

        await Assert.That(targets.Count).IsEqualTo(1);
        await Assert.That(targets[0].Url).IsEqualTo(SlideUrl);
        await Assert.That(targets[0].Width).IsEqualTo(800);
        await Assert.That(targets[0].Height).IsEqualTo(480);
        await Assert.That(targets[0].Slug).IsEqualTo(left.Slug);
        await Assert.That(targets[0].ViewId).IsEqualTo(left.ViewId);
        await Assert.That(targets[0].SlideViewId).IsEqualTo(left.SlideViewId);
    }

    [Test]
    [DisplayName("given a split slide when building targets then the content key covers both halves in position order")]
    public async Task GivenASplitSlideWhenBuildingTargetsThenTheContentKeyCoversBothHalvesInPositionOrder()
    {
        var left = HalfPlacement(ViewPosition.Left, "left", "{\"color\":\"blue\"}");
        var right = HalfPlacement(ViewPosition.Right, "right", "{\"color\":\"red\"}");
        var slide = new ResolvedSlide(SlideId.New(), Layout.Split, [right, left]);
        var expected = RenderContentKey.ForComposite(
            [
                new RenderContentPart(left.ViewId, SlideSettings.Hash(left.EffectiveSettings), 400, 480),
                new RenderContentPart(right.ViewId, SlideSettings.Hash(right.EffectiveSettings), 400, 480),
            ],
            800,
            480);

        var targets = SlideCompositionFactory.ToTargets(slide, SlideUrl);

        await Assert.That(targets[0].ContentKey).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given two split slides differing in one half when building targets then the content keys differ")]
    public async Task GivenTwoSplitSlidesDifferingInOneHalfWhenBuildingTargetsThenTheContentKeysDiffer()
    {
        var left = HalfPlacement(ViewPosition.Left, "left", "{\"color\":\"blue\"}");
        var right = HalfPlacement(ViewPosition.Right, "right", "{\"color\":\"red\"}");
        var otherRight = HalfPlacement(right.SlideViewId, right.ViewId, ViewPosition.Right, "right", "{\"color\":\"green\"}");
        var first = new ResolvedSlide(SlideId.New(), Layout.Split, [left, right]);
        var second = new ResolvedSlide(SlideId.New(), Layout.Split, [left, otherRight]);

        var firstKey = SlideCompositionFactory.ToTargets(first, SlideUrl)[0].ContentKey;
        var secondKey = SlideCompositionFactory.ToTargets(second, SlideUrl)[0].ContentKey;

        await Assert.That(firstKey).IsNotEqualTo(secondKey);
    }

    [Test]
    [DisplayName("given the same slide with changed data when building targets then the content key changes")]
    public async Task GivenTheSameSlideWithChangedDataWhenBuildingTargetsThenTheContentKeyChanges()
    {
        var slide = new ResolvedSlide(SlideId.New(), Layout.Full, [FullPlacement("{\"color\":\"blue\"}")]);

        var before = SlideCompositionFactory.ToTargets(slide, SlideUrl, [JsonDocument.Parse("{\"now\":\"13:30\"}")])[0].ContentKey;
        var after = SlideCompositionFactory.ToTargets(slide, SlideUrl, [JsonDocument.Parse("{\"now\":\"20:18\"}")])[0].ContentKey;

        await Assert.That(after).IsNotEqualTo(before);
    }

    [Test]
    [DisplayName("given the same slide with the same data when building targets then the content key is stable")]
    public async Task GivenTheSameSlideWithTheSameDataWhenBuildingTargetsThenTheContentKeyIsStable()
    {
        var slide = new ResolvedSlide(SlideId.New(), Layout.Full, [FullPlacement("{\"color\":\"blue\"}")]);

        var first = SlideCompositionFactory.ToTargets(slide, SlideUrl, [JsonDocument.Parse("{\"now\":\"13:30\"}")])[0].ContentKey;
        var second = SlideCompositionFactory.ToTargets(slide, SlideUrl, [JsonDocument.Parse("{\"now\":\"13:30\"}")])[0].ContentKey;

        await Assert.That(second).IsEqualTo(first);
    }

    [Test]
    [DisplayName("given a split slide with changed data in one half when building targets then the content key changes")]
    public async Task GivenASplitSlideWithChangedDataInOneHalfWhenBuildingTargetsThenTheContentKeyChanges()
    {
        var left = HalfPlacement(ViewPosition.Left, "left", "{}");
        var right = HalfPlacement(ViewPosition.Right, "right", "{}");
        var slide = new ResolvedSlide(SlideId.New(), Layout.Split, [left, right]);

        var before = SlideCompositionFactory.ToTargets(slide, SlideUrl, [JsonDocument.Parse("{\"a\":1}"), JsonDocument.Parse("{\"b\":1}")])[0].ContentKey;
        var after = SlideCompositionFactory.ToTargets(slide, SlideUrl, [JsonDocument.Parse("{\"a\":1}"), JsonDocument.Parse("{\"b\":2}")])[0].ContentKey;

        await Assert.That(after).IsNotEqualTo(before);
    }

    [Test]
    [DisplayName("given a split slide when building a composition then both halves carry their own entry url and position")]
    public async Task GivenASplitSlideWhenBuildingACompositionThenBothHalvesCarryTheirOwnEntryUrlAndPosition()
    {
        var left = HalfPlacement(ViewPosition.Left, "left", "{\"color\":\"blue\"}");
        var right = HalfPlacement(ViewPosition.Right, "right", "{\"color\":\"red\"}");
        var slide = new ResolvedSlide(SlideId.New(), Layout.Split, [left, right]);
        var data = new List<JsonDocument>
        {
            JsonDocument.Parse("{\"temp\":10}"),
            JsonDocument.Parse("{\"temp\":20}"),
        };

        var composition = SlideCompositionFactory.ToComposition(slide, new FakeInternalViewUrlBuilder(), data);

        await Assert.That(composition.Layout).IsEqualTo(Layout.Split);
        await Assert.That(composition.Views.Count).IsEqualTo(2);
        await Assert.That(composition.Views[0].EntryUrl.ToString())
            .IsEqualTo($"http://localhost/internal/apps/left/index.html?slide={slide.SlideId.Value}&position=Left");
        await Assert.That(composition.Views[1].EntryUrl.ToString())
            .IsEqualTo($"http://localhost/internal/apps/right/index.html?slide={slide.SlideId.Value}&position=Right");
        await Assert.That(composition.Views[0].SettingsJson.Contains("\"temp\":10", StringComparison.Ordinal)).IsTrue();
        await Assert.That(composition.Views[1].SettingsJson.Contains("\"temp\":20", StringComparison.Ordinal)).IsTrue();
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

    private static SlidePlacement HalfPlacement(ViewPosition position, string slug, string settingsJson) =>
        HalfPlacement(SlideViewId.New(), ViewId.New(), position, slug, settingsJson);

    private static SlidePlacement HalfPlacement(
        SlideViewId slideViewId,
        ViewId viewId,
        ViewPosition position,
        string slug,
        string settingsJson) => new(
        slideViewId,
        position,
        viewId,
        AppId.New(),
        slug,
        "index.html",
        JsonDocument.Parse(settingsJson),
        400,
        480);
}
