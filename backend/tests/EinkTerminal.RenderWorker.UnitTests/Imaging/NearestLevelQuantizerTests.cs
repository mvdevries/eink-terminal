using EinkTerminal.RenderWorker.Imaging;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class NearestLevelQuantizerTests
{
    [Test]
    public async Task Given_the_four_device_grays_when_quantizing_to_two_bit_then_each_maps_to_its_own_level()
    {
        var image = new GrayscaleImage(4, 1, new byte[] { 0, 85, 170, 255 });

        var quantized = NearestLevelQuantizer.Quantize(image, 2);

        await Assert.That(quantized.Indices).IsEquivalentTo(new byte[] { 0, 1, 2, 3 });
    }

    [Test]
    public async Task Given_values_between_levels_when_quantizing_to_two_bit_then_each_goes_to_the_nearest_level()
    {
        var image = new GrayscaleImage(4, 1, new byte[] { 40, 50, 200, 230 });

        var quantized = NearestLevelQuantizer.Quantize(image, 2);

        await Assert.That(quantized.Indices).IsEquivalentTo(new byte[] { 0, 1, 2, 3 });
    }

    [Test]
    public async Task Given_a_flat_mid_gray_area_when_quantizing_then_no_pattern_appears()
    {
        var samples = Enumerable.Repeat((byte)120, 64).ToArray();
        var image = new GrayscaleImage(8, 8, samples);

        var quantized = NearestLevelQuantizer.Quantize(image, 2);

        await Assert.That(quantized.Indices.Distinct().Count()).IsEqualTo(1);
    }

    [Test]
    public async Task Given_dark_and_light_values_when_quantizing_to_one_bit_then_they_become_black_and_white()
    {
        var image = new GrayscaleImage(4, 1, new byte[] { 0, 100, 160, 255 });

        var quantized = NearestLevelQuantizer.Quantize(image, 1);

        await Assert.That(quantized.Indices).IsEquivalentTo(new byte[] { 0, 0, 1, 1 });
    }
}
