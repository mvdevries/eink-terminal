using EinkTerminal.RenderWorker.Imaging;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class FloydSteinbergDithererTests
{
    [Test]
    [DisplayName("given a pure black and white pair when dithering to two bit then the endpoints map to the outer levels")]
    public async Task GivenAPureBlackAndWhitePairWhenDitheringToTwoBitThenTheEndpointsMapToTheOuterLevels()
    {
        var image = new GrayscaleImage(2, 1, new byte[] { 0, 255 });

        var dithered = FloydSteinbergDitherer.Dither(image, 2);

        await Assert.That(dithered.Indices[0]).IsEqualTo((byte)0);
        await Assert.That(dithered.Indices[1]).IsEqualTo((byte)3);
    }

    [Test]
    [DisplayName("given a value on an exact level when dithering to two bit then every pixel uses that level")]
    public async Task GivenAValueOnAnExactLevelWhenDitheringToTwoBitThenEveryPixelUsesThatLevel()
    {
        var image = Flat(4, 4, 85);

        var dithered = FloydSteinbergDitherer.Dither(image, 2);

        await Assert.That(dithered.Indices.All(index => index == 1)).IsTrue();
    }

    [Test]
    [DisplayName("given a mid gray image when dithering to one bit then both tones appear")]
    public async Task GivenAMidGrayImageWhenDitheringToOneBitThenBothTonesAppear()
    {
        var image = Flat(8, 8, 128);

        var dithered = FloydSteinbergDitherer.Dither(image, 1);

        await Assert.That(dithered.Indices.Any(index => index == 0)).IsTrue();
        await Assert.That(dithered.Indices.Any(index => index == 1)).IsTrue();
    }

    [Test]
    [DisplayName("given a one bit result when inspecting the indices then none exceed the palette")]
    public async Task GivenAOneBitResultWhenInspectingTheIndicesThenNoneExceedThePalette()
    {
        var image = Flat(8, 8, 200);

        var dithered = FloydSteinbergDitherer.Dither(image, 1);

        await Assert.That(dithered.Indices.All(index => index <= 1)).IsTrue();
    }

    private static GrayscaleImage Flat(int width, int height, byte value)
    {
        var samples = new byte[width * height];
        Array.Fill(samples, value);
        return new GrayscaleImage(width, height, samples);
    }
}
