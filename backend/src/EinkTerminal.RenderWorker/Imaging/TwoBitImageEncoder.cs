namespace EinkTerminal.RenderWorker.Imaging;

public static class TwoBitImageEncoder
{
    public static EncodedImage Encode(GrayscaleImage image, int maxBytes) => Encode(image, null, maxBytes);

    public static EncodedImage Encode(GrayscaleImage image, DitherMask? mask, int maxBytes)
    {
        var twoBit = GrayscalePngEncoder.Encode(SelectiveDitherer.Quantize(image, mask, 2));
        if (twoBit.Length <= maxBytes)
        {
            return new EncodedImage(twoBit, 2, true);
        }

        var oneBit = GrayscalePngEncoder.Encode(SelectiveDitherer.Quantize(image, mask, 1));
        return new EncodedImage(oneBit, 1, oneBit.Length <= maxBytes);
    }
}
