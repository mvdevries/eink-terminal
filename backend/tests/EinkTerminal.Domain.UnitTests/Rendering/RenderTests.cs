using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Domain.UnitTests.Rendering;

public sealed class RenderTests
{
    private static readonly DateTimeOffset Expiry = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Test]
    [DisplayName("A succeeded render keeps its image metadata")]
    public async Task ASucceededRenderKeepsItsImageMetadata()
    {
        var render = Render.Succeeded(null, null, 800, 480, "weather.png", "hash", "weather-hash-0001", 42, Expiry);

        await Assert.That(render.Status).IsEqualTo(RenderStatus.Ok);
        await Assert.That(render.ImagePath).IsEqualTo("weather.png");
        await Assert.That(render.Filename).IsEqualTo("weather-hash-0001");
        await Assert.That(render.Error).IsNull();
    }

    [Test]
    [DisplayName("A failed render carries an error and no image")]
    public async Task AFailedRenderCarriesAnErrorAndNoImage()
    {
        var render = Render.Failed(null, null, 800, 480, "worker unavailable", 0, Expiry);

        await Assert.That(render.Status).IsEqualTo(RenderStatus.Failed);
        await Assert.That(render.ImagePath).IsNull();
        await Assert.That(render.Error).IsEqualTo("worker unavailable");
    }

    [Test]
    [DisplayName("given a render when extending to a later expiry then the expiry moves forward")]
    public async Task GivenARenderWhenExtendingToALaterExpiryThenTheExpiryMovesForward()
    {
        var render = Render.Succeeded(null, null, 800, 480, "weather.png", "hash", "weather-hash-0001", 42, Expiry);

        render.ExtendExpiry(Expiry.AddHours(1));

        await Assert.That(render.ExpiresAt).IsEqualTo(Expiry.AddHours(1));
    }

    [Test]
    [DisplayName("given a render when extending to an earlier expiry then the expiry stays")]
    public async Task GivenARenderWhenExtendingToAnEarlierExpiryThenTheExpiryStays()
    {
        var render = Render.Succeeded(null, null, 800, 480, "weather.png", "hash", "weather-hash-0001", 42, Expiry);

        render.ExtendExpiry(Expiry.AddHours(-1));

        await Assert.That(render.ExpiresAt).IsEqualTo(Expiry);
    }
}
