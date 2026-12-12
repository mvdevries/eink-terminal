namespace EinkTerminal.RenderWorker.Imaging;

public sealed class GrayscaleImage
{
    public GrayscaleImage(int width, int height, byte[] samples)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }

        if (samples.Length != width * height)
        {
            throw new ArgumentException("Sample count must equal width * height.", nameof(samples));
        }

        Width = width;
        Height = height;
        Samples = samples;
    }

    public int Width { get; }

    public int Height { get; }

    public byte[] Samples { get; }
}
