using System.Buffers.Binary;
using System.IO.Compression;

namespace EinkTerminal.RenderWorker.Imaging;

public static class GrayscalePngEncoder
{
    private const byte GrayscaleColorType = 0;
    private const byte NoneFilter = 0;

    public static byte[] Encode(IndexedImage image)
    {
        var scanlines = PackScanlines(image);
        var compressed = Deflate(scanlines);

        using var output = new MemoryStream();
        output.Write(PngChunkWriter.Signature);
        PngChunkWriter.WriteChunk(output, "IHDR", BuildHeader(image));
        PngChunkWriter.WriteChunk(output, "IDAT", compressed);
        PngChunkWriter.WriteChunk(output, "IEND", ReadOnlySpan<byte>.Empty);
        return output.ToArray();
    }

    private static byte[] BuildHeader(IndexedImage image)
    {
        var header = new byte[13];
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(0), (uint)image.Width);
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(4), (uint)image.Height);
        header[8] = (byte)image.BitDepth;
        header[9] = GrayscaleColorType;
        header[10] = 0;
        header[11] = 0;
        header[12] = 0;
        return header;
    }

    private static byte[] PackScanlines(IndexedImage image)
    {
        var samplesPerByte = 8 / image.BitDepth;
        var bytesPerRow = (image.Width + samplesPerByte - 1) / samplesPerByte;
        var stride = bytesPerRow + 1;
        var mask = (1 << image.BitDepth) - 1;
        var scanlines = new byte[stride * image.Height];

        for (var y = 0; y < image.Height; y++)
        {
            var rowStart = y * stride;
            scanlines[rowStart] = NoneFilter;

            for (var x = 0; x < image.Width; x++)
            {
                var index = image.Indices[(y * image.Width) + x] & mask;
                var shift = 8 - image.BitDepth - ((x % samplesPerByte) * image.BitDepth);
                scanlines[rowStart + 1 + (x / samplesPerByte)] |= (byte)(index << shift);
            }
        }

        return scanlines;
    }

    private static byte[] Deflate(byte[] data)
    {
        using var buffer = new MemoryStream();

        using (var zlib = new ZLibStream(buffer, CompressionLevel.SmallestSize, leaveOpen: true))
        {
            zlib.Write(data, 0, data.Length);
        }

        return buffer.ToArray();
    }
}
