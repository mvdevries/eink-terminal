using System.Buffers.Binary;
using EinkTerminal.DeviceSimulator.Device;

namespace EinkTerminal.DeviceSimulator.Imaging;

public static class ImageInspector
{
    public const string PngContentType = "image/png";
    public const string JpegContentType = "image/jpeg";
    public const string BmpContentType = "image/bmp";
    public const int MaxDeviceImageBytes = 90_000;

    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    public static string DecoderContentType(string? contentType) => contentType?.ToLowerInvariant() switch
    {
        PngContentType => PngContentType,
        JpegContentType => JpegContentType,
        _ => BmpContentType,
    };

    public static bool FitsOnDevice(byte[] content) => content.Length <= MaxDeviceImageBytes;

    public static ImageDescription Describe(byte[] content, string decoderContentType) => decoderContentType switch
    {
        PngContentType => DescribePng(content),
        BmpContentType => DescribeBmp(content),
        _ => new ImageDescription("JPEG", null, null, null, null, content.Length),
    };

    private static ImageDescription DescribePng(byte[] content)
    {
        if (content.Length < 26 || !content.AsSpan(0, PngSignature.Length).SequenceEqual(PngSignature))
        {
            return new ImageDescription("PNG (invalid)", null, null, null, null, content.Length);
        }

        var width = BinaryPrimitives.ReadInt32BigEndian(content.AsSpan(16, 4));
        var height = BinaryPrimitives.ReadInt32BigEndian(content.AsSpan(20, 4));
        return new ImageDescription("PNG", width, height, content[24], PngColorType(content[25]), content.Length);
    }

    private static ImageDescription DescribeBmp(byte[] content)
    {
        if (content.Length < 30 || content[0] != 'B' || content[1] != 'M')
        {
            return new ImageDescription("BMP (invalid)", null, null, null, null, content.Length);
        }

        var width = BinaryPrimitives.ReadInt32LittleEndian(content.AsSpan(18, 4));
        var height = Math.Abs(BinaryPrimitives.ReadInt32LittleEndian(content.AsSpan(22, 4)));
        var bitDepth = BinaryPrimitives.ReadUInt16LittleEndian(content.AsSpan(28, 2));
        return new ImageDescription("BMP", width, height, bitDepth, null, content.Length);
    }

    private static string PngColorType(byte colorType) => colorType switch
    {
        0 => "grayscale",
        2 => "rgb",
        3 => "palette",
        4 => "grayscale-alpha",
        6 => "rgba",
        _ => "unknown",
    };
}
