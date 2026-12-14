using EinkTerminal.RenderWorker.Imaging;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class NearestLevelQuantizerTests
{
    [Test]
    [DisplayName("given the four device grays when quantizing to two bit then each maps to its own level")]
    public async Task GivenTheFourDeviceGraysWhenQuantizingToTwoBitThenEachMapsToItsOwnLevel()
    {
        var image = new GrayscaleImage(4, 1, new byte[] { 0, 85, 170, 255 });

        var quantized = NearestLevelQuantizer.Quantize(image, 2);

        await Assert.That(quantized.Indices).IsEquivalentTo(new byte[] { 0, 1, 2, 3 });
    }

    [Test]
    [DisplayName("given values between levels when quantizing to two bit then each goes to the nearest level")]
    public async Task GivenValuesBetweenLevelsWhenQuantizingToTwoBitThenEachGoesToTheNearestLevel()
    {
        var image = new GrayscaleImage(4, 1, new byte[] { 40, 50, 200, 230 });

        var quantized = NearestLevelQuantizer.Quantize(image, 2);

        await Assert.That(quantized.Indices).IsEquivalentTo(new byte[] { 0, 1, 2, 3 });
    }

    [Test]
    [DisplayName("given a flat mid gray area when quantizing then no pattern appears")]
    public async Task GivenAFlatMidGrayAreaWhenQuantizingThenNoPatternAppears()
    {
        var samples = Enumerable.Repeat((byte)120, 64).ToArray();
        var image = new GrayscaleImage(8, 8, samples);

        var quantized = NearestLevelQuantizer.Quantize(image, 2);

        await Assert.That(quantized.Indices.Distinct().Count()).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given dark and light values when quantizing to one bit then they become black and white")]
    public async Task GivenDarkAndLightValuesWhenQuantizingToOneBitThenTheyBecomeBlackAndWhite()
    {
        var image = new GrayscaleImage(4, 1, new byte[] { 0, 100, 160, 255 });

        var quantized = NearestLevelQuantizer.Quantize(image, 1);

        await Assert.That(quantized.Indices).IsEquivalentTo(new byte[] { 0, 0, 1, 1 });
    }
}
