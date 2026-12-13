namespace EinkTerminal.RenderWorker.Imaging;

public sealed class DitherMask
{
    private const byte Background = 255;

    private DitherMask(int width, int height, bool[] dithered)
    {
        Width = width;
        Height = height;
        Dithered = dithered;
    }

    public int Width { get; }

    public int Height { get; }

    public bool[] Dithered { get; }

    public static DitherMask FromIsolatedCapture(GrayscaleImage isolated)
    {
        var dithered = new bool[isolated.Samples.Length];
        for (var i = 0; i < dithered.Length; i++)
        {
            dithered[i] = isolated.Samples[i] < Background;
        }

        return new DitherMask(isolated.Width, isolated.Height, dithered);
    }

    public bool Fits(GrayscaleImage image) => image.Width == Width && image.Height == Height;
}
