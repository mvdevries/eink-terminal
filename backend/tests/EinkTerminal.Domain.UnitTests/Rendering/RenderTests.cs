using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Domain.UnitTests.Rendering;

public sealed class RenderTests
{
    private static readonly DateTimeOffset Expiry = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task A_succeeded_render_keeps_its_image_metadata()
    {
        var render = Render.Succeeded(null, null, 800, 480, "weather.png", "hash", "weather-hash-0001", 42, Expiry);

        await Assert.That(render.Status).IsEqualTo(RenderStatus.Ok);
        await Assert.That(render.ImagePath).IsEqualTo("weather.png");
        await Assert.That(render.Filename).IsEqualTo("weather-hash-0001");
        await Assert.That(render.Error).IsNull();
    }

    [Test]
    public async Task A_failed_render_carries_an_error_and_no_image()
    {
        var render = Render.Failed(null, null, 800, 480, "worker unavailable", 0, Expiry);

        await Assert.That(render.Status).IsEqualTo(RenderStatus.Failed);
        await Assert.That(render.ImagePath).IsNull();
        await Assert.That(render.Error).IsEqualTo("worker unavailable");
    }
}
