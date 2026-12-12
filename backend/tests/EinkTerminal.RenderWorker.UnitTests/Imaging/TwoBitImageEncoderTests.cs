using EinkTerminal.RenderWorker.Imaging;
using EinkTerminal.RenderWorker.UnitTests.Support;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class TwoBitImageEncoderTests
{
    [Test]
    public async Task Given_an_image_that_fits_when_encoding_then_it_stays_two_bit()
    {
        var image = Flat(16, 16, 128);

        var encoded = TwoBitImageEncoder.Encode(image, 90_000);

        await Assert.That(encoded.BitDepth).IsEqualTo(2);
        await Assert.That(encoded.WithinSizeLimit).IsTrue();
        await Assert.That(encoded.Bytes.Length).IsLessThanOrEqualTo(90_000);
    }

    [Test]
    public async Task Given_a_limit_the_two_bit_image_exceeds_when_encoding_then_it_falls_back_to_one_bit()
    {
        var image = Flat(16, 16, 128);

        var encoded = TwoBitImageEncoder.Encode(image, 8);

        await Assert.That(encoded.BitDepth).IsEqualTo(1);
    }

    [Test]
    public async Task Given_the_one_bit_fallback_when_it_still_exceeds_the_limit_then_it_is_not_within_the_limit()
    {
        var image = Flat(16, 16, 128);

        var encoded = TwoBitImageEncoder.Encode(image, 8);

        await Assert.That(encoded.WithinSizeLimit).IsFalse();
    }

    [Test]
    public async Task Given_the_one_bit_fallback_when_reading_its_header_then_the_bit_depth_is_one()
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
