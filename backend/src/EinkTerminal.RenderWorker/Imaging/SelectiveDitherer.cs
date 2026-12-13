namespace EinkTerminal.RenderWorker.Imaging;

public static class SelectiveDitherer
{
    public static IndexedImage Quantize(GrayscaleImage image, DitherMask? mask, int bitDepth)
    {
        if (mask is null || !mask.Fits(image))
        {
            return NearestLevelQuantizer.Quantize(image, bitDepth);
        }

        var maximum = (1 << bitDepth) - 1;
        var width = image.Width;
        var working = image.Samples.Select(sample => (float)sample).ToArray();
        var indices = new byte[working.Length];

        for (var position = 0; position < working.Length; position++)
        {
            var index = NearestIndex(working[position], maximum);
            indices[position] = index;

            if (mask.Dithered[position])
            {
                var error = working[position] - (index * 255f / maximum);
                DistributeError(working, mask, width, position, error);
            }
        }

        return new IndexedImage(image.Width, image.Height, bitDepth, indices);
    }

    private static byte NearestIndex(float value, int maximum) =>
        (byte)Math.Clamp(Math.Round(value * maximum / 255.0, MidpointRounding.AwayFromZero), 0, maximum);

    private static void DistributeError(float[] buffer, DitherMask mask, int width, int position, float error)
    {
        var x = position % width;
        var y = position / width;
        AddError(buffer, mask, width, x + 1, y, error * 7f / 16f);
        AddError(buffer, mask, width, x - 1, y + 1, error * 3f / 16f);
        AddError(buffer, mask, width, x, y + 1, error * 5f / 16f);
        AddError(buffer, mask, width, x + 1, y + 1, error * 1f / 16f);
    }

    private static void AddError(float[] buffer, DitherMask mask, int width, int x, int y, float delta)
    {
        if (x < 0 || x >= width || y >= mask.Height)
        {
            return;
        }

        var position = (y * width) + x;
        if (mask.Dithered[position])
        {
            buffer[position] += delta;
        }
    }
}
