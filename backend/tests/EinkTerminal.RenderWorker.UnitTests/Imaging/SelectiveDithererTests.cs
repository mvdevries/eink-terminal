using EinkTerminal.RenderWorker.Imaging;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class SelectiveDithererTests
{
    private static GrayscaleImage FlatGray(int width, int height, byte value) =>
        new(width, height, Enumerable.Repeat(value, width * height).ToArray());

    private static DitherMask MaskOfLeftHalf(int width, int height)
    {
        var samples = new byte[width * height];
        for (var i = 0; i < samples.Length; i++)
        {
            samples[i] = i % width < width / 2 ? (byte)0 : (byte)255;
        }

        return DitherMask.FromIsolatedCapture(new GrayscaleImage(width, height, samples));
    }

    [Test]
    [DisplayName("given no mask when quantizing then every pixel takes the nearest level")]
    public async Task GivenNoMaskWhenQuantizingThenEveryPixelTakesTheNearestLevel()
    {
        var image = FlatGray(8, 8, 120);

        var quantized = SelectiveDitherer.Quantize(image, null, 2);

        await Assert.That(quantized.Indices.Distinct().Count()).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given a masked flat gray when quantizing then the masked area gets a dither pattern")]
    public async Task GivenAMaskedFlatGrayWhenQuantizingThenTheMaskedAreaGetsADitherPattern()
    {
        var image = FlatGray(8, 8, 120);

        var quantized = SelectiveDitherer.Quantize(image, MaskOfLeftHalf(8, 8), 2);

        var masked = quantized.Indices.Where((_, i) => i % 8 < 4).Distinct().Count();
        await Assert.That(masked).IsGreaterThan(1);
    }

    [Test]
    [DisplayName("given a masked flat gray when quantizing then the unmasked area stays flat")]
    public async Task GivenAMaskedFlatGrayWhenQuantizingThenTheUnmaskedAreaStaysFlat()
    {
        var image = FlatGray(8, 8, 120);

        var quantized = SelectiveDitherer.Quantize(image, MaskOfLeftHalf(8, 8), 2);

        var unmasked = quantized.Indices.Where((_, i) => i % 8 >= 4).Distinct().ToList();
        await Assert.That(unmasked).IsEquivalentTo(new byte[] { 1 });
    }

    [Test]
    [DisplayName("given a mask of another size when quantizing then it is ignored")]
    public async Task GivenAMaskOfAnotherSizeWhenQuantizingThenItIsIgnored()
    {
        var image = FlatGray(8, 8, 120);

        var quantized = SelectiveDitherer.Quantize(image, MaskOfLeftHalf(4, 4), 2);

        await Assert.That(quantized.Indices.Distinct().Count()).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given an isolated capture when building a mask then only painted pixels are dithered")]
    public async Task GivenAnIsolatedCaptureWhenBuildingAMaskThenOnlyPaintedPixelsAreDithered()
    {
        var isolated = new GrayscaleImage(3, 1, new byte[] { 255, 0, 200 });

        var mask = DitherMask.FromIsolatedCapture(isolated);

        await Assert.That(mask.Dithered).IsEquivalentTo(new[] { false, true, true });
    }
}
