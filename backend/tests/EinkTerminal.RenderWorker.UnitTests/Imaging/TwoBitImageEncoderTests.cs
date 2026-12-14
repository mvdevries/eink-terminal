using EinkTerminal.RenderWorker.Imaging;
using EinkTerminal.RenderWorker.UnitTests.Support;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class TwoBitImageEncoderTests
{
    [Test]
    [DisplayName("given an image that fits when encoding then it stays two bit")]
    public async Task GivenAnImageThatFitsWhenEncodingThenItStaysTwoBit()
    {
        var image = Flat(16, 16, 128);

        var encoded = TwoBitImageEncoder.Encode(image, 90_000);

        await Assert.That(encoded.BitDepth).IsEqualTo(2);
        await Assert.That(encoded.WithinSizeLimit).IsTrue();
        await Assert.That(encoded.Bytes.Length).IsLessThanOrEqualTo(90_000);
    }

    [Test]
    [DisplayName("given a limit the two bit image exceeds when encoding then it falls back to one bit")]
    public async Task GivenALimitTheTwoBitImageExceedsWhenEncodingThenItFallsBackToOneBit()
    {
        var image = Flat(16, 16, 128);

        var encoded = TwoBitImageEncoder.Encode(image, 8);

        await Assert.That(encoded.BitDepth).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given the one bit fallback when it still exceeds the limit then it is not within the limit")]
    public async Task GivenTheOneBitFallbackWhenItStillExceedsTheLimitThenItIsNotWithinTheLimit()
    {
        var image = Flat(16, 16, 128);

        var encoded = TwoBitImageEncoder.Encode(image, 8);

        await Assert.That(encoded.WithinSizeLimit).IsFalse();
    }

    [Test]
    [DisplayName("given the one bit fallback when reading its header then the bit depth is one")]
    public async Task GivenTheOneBitFallbackWhenReadingItsHeaderThenTheBitDepthIsOne()
    {
        var image = Flat(16, 16, 128);

        var encoded = TwoBitImageEncoder.Encode(image, 8);
        var header = TestPng.ReadChunks(encoded.Bytes).Single(chunk => chunk.Type == "IHDR").Data;

        await Assert.That(header[8]).IsEqualTo((byte)1);
    }

    private static GrayscaleImage Flat(int width, int height, byte value)
    {
        var samples = new byte[width * height];
        Array.Fill(samples, value);
        return new GrayscaleImage(width, height, samples);
    }
}
