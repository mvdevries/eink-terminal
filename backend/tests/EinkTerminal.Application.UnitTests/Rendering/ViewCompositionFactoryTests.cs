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
    [DisplayName("given a full view when building its target then it renders full screen without a slide placement")]
    public async Task GivenAFullViewWhenBuildingItsTargetThenItRendersFullScreenWithoutASlidePlacement()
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
    [DisplayName("given a full view when building its target then the key matches a full slide placement with the same settings and data")]
    public async Task GivenAFullViewWhenBuildingItsTargetThenTheKeyMatchesAFullSlidePlacementWithTheSameSettingsAndData()
    {
        var standalone = StandaloneViews.Full();
        var hash = SlideCompositionFactory.SettingsAndDataHash(standalone.View.EffectiveSettings, standalone.Data);

        var target = ViewCompositionFactory.ToTarget(standalone.View, ViewUrl, standalone.Data);

        await Assert.That(target.ContentKey).IsEqualTo(RenderContentKey.For(standalone.View.ViewId, hash, 800, 480));
    }

    [Test]
    [DisplayName("given the same view with other data when building its target then the key differs")]
    public async Task GivenTheSameViewWithOtherDataWhenBuildingItsTargetThenTheKeyDiffers()
    {
        var standalone = StandaloneViews.Full();

        var first = ViewCompositionFactory.ToTarget(standalone.View, ViewUrl, JsonDocument.Parse("{\"temperature\":12}"));
        var second = ViewCompositionFactory.ToTarget(standalone.View, ViewUrl, JsonDocument.Parse("{\"temperature\":13}"));

        await Assert.That(second.ContentKey).IsNotEqualTo(first.ContentKey);
    }

    [Test]
    [DisplayName("given a half view when building its target then it renders as a single left pane on a full screen")]
    public async Task GivenAHalfViewWhenBuildingItsTargetThenItRendersAsASingleLeftPaneOnAFullScreen()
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
    [DisplayName("given a full view when composing then it has one full pane with the settings and data")]
    public async Task GivenAFullViewWhenComposingThenItHasOneFullPaneWithTheSettingsAndData()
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
    [DisplayName("given a half view when composing then it has one left pane in a split layout")]
    public async Task GivenAHalfViewWhenComposingThenItHasOneLeftPaneInASplitLayout()
    {
        var standalone = StandaloneViews.Half();

        var model = ViewCompositionFactory.ToComposition(standalone.View, new FakeInternalViewUrlBuilder(), standalone.Data);

        await Assert.That(model.Layout).IsEqualTo(Layout.Split);
        await Assert.That(model.Views.Count).IsEqualTo(1);
        await Assert.That(model.Views[0].Position).IsEqualTo(ViewPosition.Left);
    }

    [Test]
    [DisplayName("given the same view and data when the state differs then the content key differs")]
    public async Task GivenTheSameViewAndDataWhenTheStateDiffersThenTheContentKeyDiffers()
    {
        var view = StandaloneViews.Full();

        var first = ViewCompositionFactory.StateContentKeyOf(view.View, view.Data, DeviceScreenStateTests.Sample);
        var second = ViewCompositionFactory.StateContentKeyOf(view.View, view.Data, DeviceScreenStateTests.Sample with { NextSlideName = "Weather" });

        await Assert.That(second).IsNotEqualTo(first);
    }

    [Test]
    [DisplayName("given the same state at a later moment when building the content key then it is unchanged")]
    public async Task GivenTheSameStateAtALaterMomentWhenBuildingTheContentKeyThenItIsUnchanged()
    {
        var view = StandaloneViews.Full();

        var first = ViewCompositionFactory.StateContentKeyOf(view.View, view.Data, DeviceScreenStateTests.Sample);
        var later = ViewCompositionFactory.StateContentKeyOf(view.View, view.Data, DeviceScreenStateTests.Sample with { Now = DeviceScreenStateTests.Sample.Now.AddMinutes(17) });

        await Assert.That(later).IsEqualTo(first);
    }

    [Test]
    [DisplayName("given a state when composing the view then the entry url and payload carry it")]
    public async Task GivenAStateWhenComposingTheViewThenTheEntryUrlAndPayloadCarryIt()
    {
        var view = StandaloneViews.Full();

        var model = ViewCompositionFactory.ToComposition(view.View, new FakeInternalViewUrlBuilder(), view.Data, DeviceScreenStateTests.Sample);

        await Assert.That(model.Views[0].EntryUrl.ToString()).Contains("&state=");
        await Assert.That(model.Views[0].SettingsJson).Contains("\"deviceState\"");
    }
}
