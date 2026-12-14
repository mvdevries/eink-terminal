using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class DeviceDisplayFactoryTests
{
    private const string SleepingUrl = "http://localhost:5080/api/images/sleeping-hash-0001";
    private const string PendingUrl = "http://localhost:5080/api/images/pending-hash-0001";
    private const string ErrorUrl = "http://localhost:5080/api/images/error-hash-0001";
    private const string ContentUrl = "http://localhost:5080/api/images/slide-hash-0001";

    [Test]
    [DisplayName("given a pending render when building a display then it carries the render details")]
    public async Task GivenAPendingRenderWhenBuildingADisplayThenItCarriesTheRenderDetails()
    {
        var render = SystemRender("pending-hash-0001");

        var display = DeviceDisplayFactory.Pending(render, PendingUrl, 60);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.Pending);
        await Assert.That(display.ImageUrl).IsEqualTo(PendingUrl);
        await Assert.That(display.Filename).IsEqualTo(render.Filename);
        await Assert.That(display.RefreshRateSeconds).IsEqualTo(60);
        await Assert.That(display.RenderId).IsEqualTo(render.Id.Value);
        await Assert.That(display.RenderedAt).IsEqualTo(render.CreatedAt);
    }

    [Test]
    [DisplayName("given a sleeping resolution when building a state display then it carries the sleep end")]
    public async Task GivenASleepingResolutionWhenBuildingAStateDisplayThenItCarriesTheSleepEnd()
    {
        var render = SystemRender("sleeping-hash-0001");
        var until = new DateTimeOffset(2026, 12, 14, 14, 17, 0, TimeSpan.Zero);
        var resolution = ScheduleResolution.Sleeping(3600, until.AddHours(-2), until, null);

        var display = DeviceDisplayFactory.ForState(resolution, render, SleepingUrl);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.Sleeping);
        await Assert.That(display.ImageUrl).IsEqualTo(SleepingUrl);
        await Assert.That(display.Filename).IsEqualTo(render.Filename);
        await Assert.That(display.RefreshRateSeconds).IsEqualTo(3600);
        await Assert.That(display.SleepUntil).IsEqualTo(until);
    }

    [Test]
    [DisplayName("given a nothing scheduled resolution when building a state display then it has no sleep end")]
    public async Task GivenANothingScheduledResolutionWhenBuildingAStateDisplayThenItHasNoSleepEnd()
    {
        var render = SystemRender("empty-hash-0001");

        var display = DeviceDisplayFactory.ForState(ScheduleResolution.NothingScheduled(3600), render, SleepingUrl);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.NothingScheduled);
        await Assert.That(display.SleepUntil).IsNull();
        await Assert.That(display.RenderId).IsEqualTo(render.Id.Value);
    }

    [Test]
    [DisplayName("given a display kind when naming it then the api name is used")]
    [Arguments(DisplayKind.Content, "content")]
    [Arguments(DisplayKind.Pending, "pending")]
    [Arguments(DisplayKind.Sleeping, "sleeping")]
    [Arguments(DisplayKind.NothingScheduled, "nothingScheduled")]
    [Arguments(DisplayKind.Error, "error")]
    public async Task GivenADisplayKindWhenNamingItThenTheApiNameIsUsed(DisplayKind kind, string expected)
    {
        var name = DeviceDisplayFactory.KindName(kind);

        await Assert.That(name).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given an error render when building a display then it carries the render details")]
    public async Task GivenAnErrorRenderWhenBuildingADisplayThenItCarriesTheRenderDetails()
    {
        var render = SystemRender("error-hash-0001");

        var display = DeviceDisplayFactory.Error(render, ErrorUrl, 120);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.Error);
        await Assert.That(display.ImageUrl).IsEqualTo(ErrorUrl);
        await Assert.That(display.Filename).IsEqualTo(render.Filename);
        await Assert.That(display.RefreshRateSeconds).IsEqualTo(120);
        await Assert.That(display.RenderId).IsEqualTo(render.Id.Value);
    }

    [Test]
    [DisplayName("given a render when building content then it carries the render details")]
    public async Task GivenARenderWhenBuildingContentThenItCarriesTheRenderDetails()
    {
        var render = SucceededRender();

        var display = DeviceDisplayFactory.Content(render, ContentUrl, 300);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.Content);
        await Assert.That(display.ImageUrl).IsEqualTo(ContentUrl);
        await Assert.That(display.Filename).IsEqualTo(render.Filename);
        await Assert.That(display.RefreshRateSeconds).IsEqualTo(300);
        await Assert.That(display.RenderId).IsEqualTo(render.Id.Value);
        await Assert.That(display.RenderedAt).IsEqualTo(render.CreatedAt);
    }

    [Test]
    [DisplayName("given an active slide with an ok render when selecting then it is content")]
    public async Task GivenAnActiveSlideWithAnOkRenderWhenSelectingThenItIsContent()
    {
        var resolution = new ScheduleResolution(ScheduleOutcome.Slide, 300, null, null);

        var selection = DeviceDisplayFactory.Select(resolution, SucceededRender(), null);

        await Assert.That(selection).IsEqualTo(DisplaySelection.Content);
    }

    [Test]
    [DisplayName("given an active slide with only a failed render when selecting then it is error")]
    public async Task GivenAnActiveSlideWithOnlyAFailedRenderWhenSelectingThenItIsError()
    {
        var resolution = new ScheduleResolution(ScheduleOutcome.Slide, 300, null, null);

        var selection = DeviceDisplayFactory.Select(resolution, okRender: null, FailedRender());

        await Assert.That(selection).IsEqualTo(DisplaySelection.Error);
    }

    [Test]
    [DisplayName("given an active slide without any render when selecting then it is nothing scheduled")]
    public async Task GivenAnActiveSlideWithoutAnyRenderWhenSelectingThenItIsNothingScheduled()
    {
        var resolution = new ScheduleResolution(ScheduleOutcome.Slide, 120, null, null);

        var selection = DeviceDisplayFactory.Select(resolution, okRender: null, failedRender: null);

        await Assert.That(selection).IsEqualTo(DisplaySelection.NothingScheduled);
    }

    [Test]
    [DisplayName("given a sleeping resolution when selecting then it is sleeping")]
    public async Task GivenASleepingResolutionWhenSelectingThenItIsSleeping()
    {
        var now = DateTimeOffset.UnixEpoch;
        var resolution = ScheduleResolution.Sleeping(3600, now, now.AddHours(1), null);

        var selection = DeviceDisplayFactory.Select(resolution, SucceededRender(), FailedRender());

        await Assert.That(selection).IsEqualTo(DisplaySelection.Sleeping);
    }

    [Test]
    [DisplayName("given nothing scheduled when selecting then it is nothing scheduled")]
    public async Task GivenNothingScheduledWhenSelectingThenItIsNothingScheduled()
    {
        var resolution = ScheduleResolution.NothingScheduled(3600);

        var selection = DeviceDisplayFactory.Select(resolution, SucceededRender(), FailedRender());

        await Assert.That(selection).IsEqualTo(DisplaySelection.NothingScheduled);
    }

    private static Render SucceededRender() =>
        Render.Succeeded(null, SlideViewId.New(), 800, 480, "image.png", "hash", "slide-hash-0001", 1, DateTimeOffset.UnixEpoch);

    private static Render SystemRender(string filename) =>
        Render.Succeeded(null, null, 800, 480, "image.png", "hash", filename, 1, DateTimeOffset.UnixEpoch);

    private static Render FailedRender() =>
        Render.Failed(null, SlideViewId.New(), 800, 480, "boom", 1, DateTimeOffset.UnixEpoch);
}
