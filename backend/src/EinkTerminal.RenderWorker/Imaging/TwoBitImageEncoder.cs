namespace EinkTerminal.RenderWorker.Imaging;

public static class TwoBitImageEncoder
{
    public static EncodedImage Encode(GrayscaleImage image, int maxBytes)
    {
        var twoBit = GrayscalePngEncoder.Encode(FloydSteinbergDitherer.Dither(image, 2));
        if (twoBit.Length <= maxBytes)
        {
            return new EncodedImage(twoBit, 2, true);
        }

        var oneBit = GrayscalePngEncoder.Encode(FloydSteinbergDitherer.Dither(image, 1));
        return new EncodedImage(oneBit, 1, oneBit.Length <= maxBytes);
    }
}
