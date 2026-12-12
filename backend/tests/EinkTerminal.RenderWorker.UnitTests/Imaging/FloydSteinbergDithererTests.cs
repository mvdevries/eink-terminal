using EinkTerminal.RenderWorker.Imaging;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class FloydSteinbergDithererTests
{
    [Test]
    public async Task Given_a_pure_black_and_white_pair_when_dithering_to_two_bit_then_the_endpoints_map_to_the_outer_levels()
    {
        var image = new GrayscaleImage(2, 1, new byte[] { 0, 255 });

        var dithered = FloydSteinbergDitherer.Dither(image, 2);

        await Assert.That(dithered.Indices[0]).IsEqualTo((byte)0);
        await Assert.That(dithered.Indices[1]).IsEqualTo((byte)3);
    }

    [Test]
    public async Task Given_a_value_on_an_exact_level_when_dithering_to_two_bit_then_every_pixel_uses_that_level()
    {
        var image = Flat(4, 4, 85);

        var dithered = FloydSteinbergDitherer.Dither(image, 2);

        await Assert.That(dithered.Indices.All(index => index == 1)).IsTrue();
    }

    [Test]
    public async Task Given_a_mid_gray_image_when_dithering_to_one_bit_then_both_tones_appear()
    {
        var image = Flat(8, 8, 128);

        var dithered = FloydSteinbergDitherer.Dither(image, 1);

        await Assert.That(dithered.Indices.Any(index => index == 0)).IsTrue();
        await Assert.That(dithered.Indices.Any(index => index == 1)).IsTrue();
    }

    [Test]
    public async Task Given_a_one_bit_result_when_inspecting_the_indices_then_none_exceed_the_palette()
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
