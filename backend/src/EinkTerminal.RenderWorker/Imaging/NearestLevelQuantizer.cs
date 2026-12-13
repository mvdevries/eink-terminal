namespace EinkTerminal.RenderWorker.Imaging;

public static class NearestLevelQuantizer
{
    public static IndexedImage Quantize(GrayscaleImage image, int bitDepth)
    {
        var maximum = (1 << bitDepth) - 1;
        var indices = new byte[image.Samples.Length];

        for (var i = 0; i < indices.Length; i++)
        {
            indices[i] = NearestIndex(image.Samples[i], maximum);
        }

        return new IndexedImage(image.Width, image.Height, bitDepth, indices);
    }

    private static byte NearestIndex(byte sample, int maximum) =>
        (byte)Math.Round(sample * maximum / 255.0, MidpointRounding.AwayFromZero);
}
