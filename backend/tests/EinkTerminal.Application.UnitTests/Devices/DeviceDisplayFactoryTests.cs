using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class DeviceDisplayFactoryTests
{
    private const string IdleUrl = "http://localhost:5080/internal/render/system/idle";
    private const string PendingUrl = "http://localhost:5080/internal/render/system/pending";
    private const string ContentUrl = "http://localhost:5080/api/images/slide-hash-0001";

    [Test]
    public async Task given_a_pending_device_when_building_a_display_then_it_is_pending_without_a_render()
    {
        var display = DeviceDisplayFactory.Pending(PendingUrl, 60);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.Pending);
        await Assert.That(display.ImageUrl).IsEqualTo(PendingUrl);
        await Assert.That(display.Filename).IsEqualTo(string.Empty);
        await Assert.That(display.RefreshRateSeconds).IsEqualTo(60);
        await Assert.That(display.RenderId).IsNull();
        await Assert.That(display.RenderedAt).IsNull();
    }

    [Test]
    public async Task given_an_active_slide_with_a_render_when_building_a_display_then_it_is_content_from_that_render()
    {
        var render = SucceededRender();
        var resolution = new ScheduleResolution(ScheduleOutcome.Slide, 300, null, null);

        var display = DeviceDisplayFactory.ForSchedule(resolution, render, IdleUrl, ContentUrl);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.Content);
        await Assert.That(display.ImageUrl).IsEqualTo(ContentUrl);
        await Assert.That(display.Filename).IsEqualTo(render.Filename);
        await Assert.That(display.RefreshRateSeconds).IsEqualTo(300);
        await Assert.That(display.RenderId).IsEqualTo(render.Id.Value);
        await Assert.That(display.RenderedAt).IsEqualTo(render.CreatedAt);
    }

    [Test]
    public async Task given_an_active_slide_without_a_render_when_building_a_display_then_it_falls_back_to_idle()
    {
        var resolution = new ScheduleResolution(ScheduleOutcome.Slide, 120, null, null);

        var display = DeviceDisplayFactory.ForSchedule(resolution, render: null, IdleUrl, ContentUrl);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.Idle);
        await Assert.That(display.ImageUrl).IsEqualTo(IdleUrl);
        await Assert.That(display.Filename).IsEqualTo(string.Empty);
        await Assert.That(display.RefreshRateSeconds).IsEqualTo(120);
        await Assert.That(display.RenderId).IsNull();
    }

    [Test]
    public async Task given_no_active_slide_when_building_a_display_then_it_is_idle_with_the_scheduler_refresh()
    {
        var resolution = ScheduleResolution.Idle(3600);

        var display = DeviceDisplayFactory.ForSchedule(resolution, SucceededRender(), IdleUrl, ContentUrl);

        await Assert.That(display.Kind).IsEqualTo(DisplayKind.Idle);
        await Assert.That(display.ImageUrl).IsEqualTo(IdleUrl);
        await Assert.That(display.RefreshRateSeconds).IsEqualTo(3600);
    }

    [Test]
    [Arguments(60)]
    [Arguments(900)]
    [Arguments(3600)]
    public async Task given_a_clamped_scheduler_refresh_when_building_content_then_the_display_carries_it_unchanged(int refreshRateSeconds)
    {
        var resolution = new ScheduleResolution(ScheduleOutcome.Slide, refreshRateSeconds, null, null);

        var display = DeviceDisplayFactory.ForSchedule(resolution, SucceededRender(), IdleUrl, ContentUrl);

        await Assert.That(display.RefreshRateSeconds).IsEqualTo(refreshRateSeconds);
    }

    private static Render SucceededRender() =>
        Render.Succeeded(null, SlideViewId.New(), 800, 480, "image.png", "hash", "slide-hash-0001", 1, DateTimeOffset.UnixEpoch);
}
