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
    public async Task Given_no_mask_when_quantizing_then_every_pixel_takes_the_nearest_level()
    {
        var image = FlatGray(8, 8, 120);

        var quantized = SelectiveDitherer.Quantize(image, null, 2);

        await Assert.That(quantized.Indices.Distinct().Count()).IsEqualTo(1);
    }

    [Test]
    public async Task Given_a_masked_flat_gray_when_quantizing_then_the_masked_area_gets_a_dither_pattern()
    {
        var image = FlatGray(8, 8, 120);

        var quantized = SelectiveDitherer.Quantize(image, MaskOfLeftHalf(8, 8), 2);

        var masked = quantized.Indices.Where((_, i) => i % 8 < 4).Distinct().Count();
        await Assert.That(masked).IsGreaterThan(1);
    }

    [Test]
    public async Task Given_a_masked_flat_gray_when_quantizing_then_the_unmasked_area_stays_flat()
    {
        var image = FlatGray(8, 8, 120);

        var quantized = SelectiveDitherer.Quantize(image, MaskOfLeftHalf(8, 8), 2);

        var unmasked = quantized.Indices.Where((_, i) => i % 8 >= 4).Distinct().ToList();
        await Assert.That(unmasked).IsEquivalentTo(new byte[] { 1 });
    }

    [Test]
    public async Task Given_a_mask_of_another_size_when_quantizing_then_it_is_ignored()
    {
        var image = FlatGray(8, 8, 120);

        var quantized = SelectiveDitherer.Quantize(image, MaskOfLeftHalf(4, 4), 2);

        await Assert.That(quantized.Indices.Distinct().Count()).IsEqualTo(1);
    }

    [Test]
    public async Task Given_an_isolated_capture_when_building_a_mask_then_only_painted_pixels_are_dithered()
    {
        var isolated = new GrayscaleImage(3, 1, new byte[] { 255, 0, 200 });

        var mask = DitherMask.FromIsolatedCapture(isolated);

        await Assert.That(mask.Dithered).IsEquivalentTo(new[] { false, true, true });
    }
}
