using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class DeviceDisplayFactoryTests
{
    private const string IdleUrl = "http://localhost:5080/api/images/idle-hash-0001";
    private const string PendingUrl = "http://localhost:5080/api/images/pending-hash-0001";
    private const string ErrorUrl = "http://localhost:5080/api/images/error-hash-0001";
    private const string ContentUrl = "http://localhost:5080/api/images/slide-hash-0001";

    [Test]
    public async Task given_a_pending_render_when_building_a_display_then_it_carries_the_render_details()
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
    public async Task given_an_idle_render_when_building_a_display_then_it_carries_the_render_details()
    {
        var render = SystemRender("idle-hash-0001");

        var display = DeviceDisplayFactory.Idle(render, IdleUrl, 3600);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.Idle);
        await Assert.That(display.ImageUrl).IsEqualTo(IdleUrl);
        await Assert.That(display.Filename).IsEqualTo(render.Filename);
        await Assert.That(display.RefreshRateSeconds).IsEqualTo(3600);
        await Assert.That(display.RenderId).IsEqualTo(render.Id.Value);
    }

    [Test]
    public async Task given_an_error_render_when_building_a_display_then_it_carries_the_render_details()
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
    public async Task given_a_render_when_building_content_then_it_carries_the_render_details()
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
    public async Task given_an_active_slide_with_an_ok_render_when_selecting_then_it_is_content()
    {
        var resolution = new ScheduleResolution(ScheduleOutcome.Slide, 300, null, null);

        var selection = DeviceDisplayFactory.Select(resolution, SucceededRender(), null);

        await Assert.That(selection).IsEqualTo(DisplaySelection.Content);
    }

    [Test]
    public async Task given_an_active_slide_with_only_a_failed_render_when_selecting_then_it_is_error()
    {
        var resolution = new ScheduleResolution(ScheduleOutcome.Slide, 300, null, null);

        var selection = DeviceDisplayFactory.Select(resolution, okRender: null, FailedRender());

        await Assert.That(selection).IsEqualTo(DisplaySelection.Error);
    }

    [Test]
    public async Task given_an_active_slide_without_any_render_when_selecting_then_it_is_idle()
    {
        var resolution = new ScheduleResolution(ScheduleOutcome.Slide, 120, null, null);

        var selection = DeviceDisplayFactory.Select(resolution, okRender: null, failedRender: null);

        await Assert.That(selection).IsEqualTo(DisplaySelection.Idle);
    }

    [Test]
    public async Task given_no_active_slide_when_selecting_then_it_is_idle()
    {
        var resolution = ScheduleResolution.Idle(3600);

        var selection = DeviceDisplayFactory.Select(resolution, SucceededRender(), FailedRender());

        await Assert.That(selection).IsEqualTo(DisplaySelection.Idle);
    }

    private static Render SucceededRender() =>
        Render.Succeeded(null, SlideViewId.New(), 800, 480, "image.png", "hash", "slide-hash-0001", 1, DateTimeOffset.UnixEpoch);

    private static Render SystemRender(string filename) =>
        Render.Succeeded(null, null, 800, 480, "image.png", "hash", filename, 1, DateTimeOffset.UnixEpoch);

    private static Render FailedRender() =>
        Render.Failed(null, SlideViewId.New(), 800, 480, "boom", 1, DateTimeOffset.UnixEpoch);
}
