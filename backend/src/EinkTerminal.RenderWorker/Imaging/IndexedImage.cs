namespace EinkTerminal.RenderWorker.Imaging;

public sealed class IndexedImage
{
    public IndexedImage(int width, int height, int bitDepth, byte[] indices)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }

        if (bitDepth is not (1 or 2))
        {
            throw new ArgumentOutOfRangeException(nameof(bitDepth), "Only 1-bit and 2-bit images are supported.");
        }

        if (indices.Length != width * height)
        {
            throw new ArgumentException("Index count must equal width * height.", nameof(indices));
        }

        Width = width;
        Height = height;
        BitDepth = bitDepth;
        Indices = indices;
    }

    public int Width { get; }

    public int Height { get; }

    public int BitDepth { get; }

    public byte[] Indices { get; }
}
