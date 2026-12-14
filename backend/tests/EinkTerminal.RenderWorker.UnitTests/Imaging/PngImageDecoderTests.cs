using EinkTerminal.RenderWorker.Imaging;
using EinkTerminal.RenderWorker.UnitTests.Support;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class PngImageDecoderTests
{
    [Test]
    [DisplayName("given an eight bit grayscale png when decoding then the samples are preserved")]
    public async Task GivenAnEightBitGrayscalePngWhenDecodingThenTheSamplesArePreserved()
    {
        var pixels = new byte[] { 10, 20, 30, 40 };
        var png = TestPng.Build(2, 2, colorType: 0, channels: 1, filter: 0, pixels);

        var image = PngImageDecoder.Decode(png);

        await Assert.That(image.Width).IsEqualTo(2);
        await Assert.That(image.Height).IsEqualTo(2);
        await Assert.That(image.Samples).IsEquivalentTo(pixels);
    }

    [Test]
    [DisplayName("given an rgba png when decoding then the pixel is converted to luminance")]
    public async Task GivenAnRgbaPngWhenDecodingThenThePixelIsConvertedToLuminance()
    {
        var pixels = new byte[] { 100, 150, 200, 255 };
        var png = TestPng.Build(1, 1, colorType: 6, channels: 4, filter: 0, pixels);

        var image = PngImageDecoder.Decode(png);

        await Assert.That(image.Samples[0]).IsEqualTo((byte)140);
    }

    [Test]
    [DisplayName("given a paeth filtered png when decoding then the rows are reconstructed")]
    public async Task GivenAPaethFilteredPngWhenDecodingThenTheRowsAreReconstructed()
    {
        var pixels = new byte[] { 10, 60, 120, 200, 40, 80 };
        var png = TestPng.Build(3, 2, colorType: 0, channels: 1, filter: 4, pixels);

        var image = PngImageDecoder.Decode(png);

        await Assert.That(image.Samples).IsEquivalentTo(pixels);
    }

    [Test]
    [DisplayName("given bytes without a png signature when decoding then it throws")]
    public async Task GivenBytesWithoutAPngSignatureWhenDecodingThenItThrows()
    {
        var notPng = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        await Assert.That(() => PngImageDecoder.Decode(notPng)).Throws<InvalidDataException>();
    }
}
