using System.Buffers.Binary;

namespace EinkTerminal.DeviceSimulator.Tests.Support;

public static class TestImages
{
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    public static byte[] TwoBitPng(int width = 800, int height = 480) => PngHeader(width, height, bitDepth: 2);

    public static byte[] OneBitPng(int width = 800, int height = 480) => PngHeader(width, height, bitDepth: 1);

    public static byte[] Oversized() => new byte[90_001];

    private static byte[] PngHeader(int width, int height, byte bitDepth)
    {
        var content = new byte[33];
        PngSignature.CopyTo(content, 0);
        BinaryPrimitives.WriteInt32BigEndian(content.AsSpan(8, 4), 13);
        "IHDR"u8.CopyTo(content.AsSpan(12, 4));
        BinaryPrimitives.WriteInt32BigEndian(content.AsSpan(16, 4), width);
        BinaryPrimitives.WriteInt32BigEndian(content.AsSpan(20, 4), height);
        content[24] = bitDepth;
        content[25] = 0;
        return content;
    }
}
