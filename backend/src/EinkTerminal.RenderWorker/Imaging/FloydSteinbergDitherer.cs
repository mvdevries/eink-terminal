namespace EinkTerminal.RenderWorker.Imaging;

public static class FloydSteinbergDitherer
{
    public static IndexedImage Dither(GrayscaleImage image, int bitDepth)
    {
        var levels = BuildLevels(bitDepth);
        var width = image.Width;
        var height = image.Height;

        var working = new float[width * height];
        for (var i = 0; i < working.Length; i++)
        {
            working[i] = image.Samples[i];
        }

        var indices = new byte[width * height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var position = (y * width) + x;
                var oldValue = working[position];
                var index = NearestLevel(levels, oldValue);
                indices[position] = (byte)index;

                var error = oldValue - levels[index];
                DistributeError(working, width, height, x, y, error);
            }
        }

        return new IndexedImage(width, height, bitDepth, indices);
    }

    private static int[] BuildLevels(int bitDepth)
    {
        var count = 1 << bitDepth;
        var levels = new int[count];
        var maximum = count - 1;

        for (var i = 0; i < count; i++)
        {
            levels[i] = i * 255 / maximum;
        }

        return levels;
    }

    private static int NearestLevel(int[] levels, float value)
    {
        var best = 0;
        var bestDistance = float.MaxValue;

        for (var i = 0; i < levels.Length; i++)
        {
            var distance = Math.Abs(value - levels[i]);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }

        return best;
    }

    private static void DistributeError(float[] buffer, int width, int height, int x, int y, float error)
    {
        AddError(buffer, width, height, x + 1, y, error * 7f / 16f);
        AddError(buffer, width, height, x - 1, y + 1, error * 3f / 16f);
        AddError(buffer, width, height, x, y + 1, error * 5f / 16f);
        AddError(buffer, width, height, x + 1, y + 1, error * 1f / 16f);
    }

    private static void AddError(float[] buffer, int width, int height, int x, int y, float delta)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
        {
            return;
        }

        buffer[(y * width) + x] += delta;
    }
}
