using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Ports;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Testing;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class StateScreenRendererTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 12, 30, 20, TimeSpan.Zero);
    private static readonly DeviceId Device = DeviceId.New();

    [Test]
    [DisplayName("given a sleeping device with a chosen view when rendering then the view is rendered and recorded")]
    public async Task GivenASleepingDeviceWithAChosenViewWhenRenderingThenTheViewIsRenderedAndRecorded()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full("sleepy"));
        var settings = Settings(sleep: standalone.View.ViewId);

        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now, CancellationToken.None);

        var renderId = context.Registry.Find(Device, ScheduleOutcome.Sleeping, standalone.View.ViewId);
        await Assert.That(renderId).IsNotNull();
        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
        await Assert.That(context.Client.Calls[0].Url.ToString()).Contains($"internal/render/views/{standalone.View.ViewId.Value}?state=");
        await Assert.That(context.Source.Calls[0].RefreshData).IsTrue();
    }

    [Test]
    [DisplayName("given an unchanged state when rendering minutes later then the render is reused without a new row")]
    public async Task GivenAnUnchangedStateWhenRenderingMinutesLaterThenTheRenderIsReusedWithoutANewRow()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());
        var settings = Settings(sleep: standalone.View.ViewId);

        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now, CancellationToken.None);
        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now.AddMinutes(1), CancellationToken.None);
        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now.AddMinutes(30), CancellationToken.None);

        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
        await Assert.That(context.Repository.Stored.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given a later sleep end when rendering again then a new render is made")]
    public async Task GivenALaterSleepEndWhenRenderingAgainThenANewRenderIsMade()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());
        var settings = Settings(sleep: standalone.View.ViewId);

        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now, CancellationToken.None);
        await context.Renderer.RenderAsync(Device, Sleeping() with { SleepUntil = Now.AddHours(3) }, settings, Now, CancellationToken.None);

        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given another next slide when rendering again then a new render is made")]
    public async Task GivenAnotherNextSlideWhenRenderingAgainThenANewRenderIsMade()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());
        var settings = Settings(sleep: standalone.View.ViewId);

        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now, CancellationToken.None);
        await context.Renderer.RenderAsync(Device, Sleeping() with { NextSlideName = "Weather" }, settings, Now, CancellationToken.None);

        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given another app count when rendering again then a new render is made")]
    public async Task GivenAnotherAppCountWhenRenderingAgainThenANewRenderIsMade()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());

        await context.Renderer.RenderAsync(Device, Sleeping(), Settings(sleep: standalone.View.ViewId), Now, CancellationToken.None);
        await context.Renderer.RenderAsync(Device, Sleeping(), Settings(sleep: standalone.View.ViewId) with { AppCount = 5 }, Now, CancellationToken.None);

        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given new app data when rendering again then a new render is made")]
    public async Task GivenNewAppDataWhenRenderingAgainThenANewRenderIsMade()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full(data: "{\"temperature\":12}"));
        var settings = Settings(sleep: standalone.View.ViewId);
        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now, CancellationToken.None);
        context.Source.Add(standalone with { Data = System.Text.Json.JsonDocument.Parse("{\"temperature\":14}") });

        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now.AddMinutes(1), CancellationToken.None);

        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given nothing scheduled with only a sleep view chosen when rendering then nothing is rendered")]
    public async Task GivenNothingScheduledWithOnlyASleepViewChosenWhenRenderingThenNothingIsRendered()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());
        var settings = Settings(sleep: standalone.View.ViewId);

        await context.Renderer.RenderAsync(Device, ScheduleResolution.NothingScheduled(3600), settings, Now, CancellationToken.None);

        await Assert.That(context.Client.Calls.Count).IsEqualTo(0);
        await Assert.That(context.Registry.Find(Device, ScheduleOutcome.NothingScheduled, standalone.View.ViewId)).IsNull();
    }

    [Test]
    [DisplayName("given nothing scheduled with a chosen view when rendering then it is recorded for that state")]
    public async Task GivenNothingScheduledWithAChosenViewWhenRenderingThenItIsRecordedForThatState()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());
        var settings = Settings(nothing: standalone.View.ViewId);

        await context.Renderer.RenderAsync(Device, ScheduleResolution.NothingScheduled(3600), settings, Now, CancellationToken.None);

        await Assert.That(context.Registry.Find(Device, ScheduleOutcome.NothingScheduled, standalone.View.ViewId)).IsNotNull();
        await Assert.That(context.Registry.Find(Device, ScheduleOutcome.Sleeping, standalone.View.ViewId)).IsNull();
    }

    [Test]
    [DisplayName("given a failing render when rendering then an earlier render is forgotten")]
    public async Task GivenAFailingRenderWhenRenderingThenAnEarlierRenderIsForgotten()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());
        var settings = Settings(sleep: standalone.View.ViewId);
        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now, CancellationToken.None);
        var failing = new Context(new ThrowingRenderClient(), context.Registry, context.Source);

        await failing.Renderer.RenderAsync(Device, Sleeping(), settings, Now.AddMinutes(1), CancellationToken.None);

        await Assert.That(context.Registry.Find(Device, ScheduleOutcome.Sleeping, standalone.View.ViewId)).IsNull();
    }

    [Test]
    [DisplayName("given a chosen view that no longer exists when rendering then the device falls back")]
    public async Task GivenAChosenViewThatNoLongerExistsWhenRenderingThenTheDeviceFallsBack()
    {
        var context = new Context();
        var missing = ViewId.New();
        context.Registry.Record(Device, new StateScreenRender(ScheduleOutcome.Sleeping, missing, RenderId.New()));

        await context.Renderer.RenderAsync(Device, Sleeping(), Settings(sleep: missing), Now, CancellationToken.None);

        await Assert.That(context.Registry.Find(Device, ScheduleOutcome.Sleeping, missing)).IsNull();
        await Assert.That(context.Client.Calls.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given an active slide when rendering then any state render is forgotten")]
    public async Task GivenAnActiveSlideWhenRenderingThenAnyStateRenderIsForgotten()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());
        var settings = Settings(sleep: standalone.View.ViewId);
        await context.Renderer.RenderAsync(Device, Sleeping(), settings, Now, CancellationToken.None);
        var plan = SlidePlan.WithSlides(1);

        await context.Renderer.RenderAsync(Device, ScheduleResolution.OnSlide(SlidePlan.BlockId(plan), SlidePlan.Slide(plan, 0), 60), settings, Now, CancellationToken.None);

        await Assert.That(context.Registry.Find(Device, ScheduleOutcome.Sleeping, standalone.View.ViewId)).IsNull();
    }

    private static ScheduleResolution Sleeping() =>
        ScheduleResolution.Sleeping(3600, Now.AddHours(-1), Now.AddHours(2), null) with { NextSlideName = "Agenda" };

    private static StateScreenSettings Settings(ViewId? sleep = null, ViewId? nothing = null) =>
        new(sleep, nothing, "UTC", 2);

    private sealed class Context
    {
        public Context()
            : this(new FakeRenderClient(), new StateScreenRenderRegistry(), new StubStandaloneViewSource())
        {
        }

        public Context(IRenderClient client, StateScreenRenderRegistry registry, StubStandaloneViewSource source)
        {
            Client = client as FakeRenderClient ?? new FakeRenderClient();
            Registry = registry;
            Source = source;
            var pipeline = new RenderPipeline(Repository, client, Images, new InMemoryScreenNumbers(), new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
            Renderer = new StateScreenRenderer(Source, new FakeInternalViewUrlBuilder(), pipeline, Registry);
        }

        public StubStandaloneViewSource Source { get; }

        public InMemoryRenderRepository Repository { get; } = new();

        public FakeRenderClient Client { get; }

        public InMemoryImageStore Images { get; } = new();

        public StateScreenRenderRegistry Registry { get; }

        public StateScreenRenderer Renderer { get; }

        public StandaloneView AddView(StandaloneView view)
        {
            Source.Add(view);
            return view;
        }
    }
}
