using EinkTerminal.RenderWorker.Imaging;
using EinkTerminal.RenderWorker.UnitTests.Support;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class PngImageDecoderTests
{
    [Test]
    public async Task Given_an_eight_bit_grayscale_png_when_decoding_then_the_samples_are_preserved()
    {
        var pixels = new byte[] { 10, 20, 30, 40 };
        var png = TestPng.Build(2, 2, colorType: 0, channels: 1, filter: 0, pixels);

        var image = PngImageDecoder.Decode(png);

        await Assert.That(image.Width).IsEqualTo(2);
        await Assert.That(image.Height).IsEqualTo(2);
        await Assert.That(image.Samples).IsEquivalentTo(pixels);
    }

    [Test]
    public async Task Given_an_rgba_png_when_decoding_then_the_pixel_is_converted_to_luminance()
    {
        var pixels = new byte[] { 100, 150, 200, 255 };
        var png = TestPng.Build(1, 1, colorType: 6, channels: 4, filter: 0, pixels);

        var image = PngImageDecoder.Decode(png);

        await Assert.That(image.Samples[0]).IsEqualTo((byte)140);
    }

    [Test]
    public async Task Given_a_paeth_filtered_png_when_decoding_then_the_rows_are_reconstructed()
    {
        var pixels = new byte[] { 10, 60, 120, 200, 40, 80 };
        var png = TestPng.Build(3, 2, colorType: 0, channels: 1, filter: 4, pixels);

        var image = PngImageDecoder.Decode(png);

        await Assert.That(image.Samples).IsEquivalentTo(pixels);
    }

    [Test]
    public async Task Given_bytes_without_a_png_signature_when_decoding_then_it_throws()
    {
        var notPng = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        await Assert.That(() => PngImageDecoder.Decode(notPng)).Throws<InvalidDataException>();
    }
}
