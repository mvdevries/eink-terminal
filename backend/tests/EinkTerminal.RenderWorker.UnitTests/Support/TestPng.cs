using System.Buffers.Binary;
using System.IO.Compression;
using EinkTerminal.RenderWorker.Imaging;

namespace EinkTerminal.RenderWorker.UnitTests.Support;

internal static class TestPng
{
    public static byte[] Build(int width, int height, byte colorType, int channels, byte filter, byte[] pixels)
    {
        var scanlines = Filter(width, height, channels, filter, pixels);
        var compressed = Deflate(scanlines);

        using var output = new MemoryStream();
        output.Write(PngChunkWriter.Signature);
        PngChunkWriter.WriteChunk(output, "IHDR", BuildHeader(width, height, colorType));
        PngChunkWriter.WriteChunk(output, "IDAT", compressed);
        PngChunkWriter.WriteChunk(output, "IEND", ReadOnlySpan<byte>.Empty);
        return output.ToArray();
    }

    public static IReadOnlyList<(string Type, byte[] Data)> ReadChunks(byte[] png)
    {
        var chunks = new List<(string, byte[])>();
        var offset = 8;

        while (offset + 12 <= png.Length)
        {
            var length = (int)BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(offset, 4));
            var type = System.Text.Encoding.ASCII.GetString(png, offset + 4, 4);
            var data = png.AsSpan(offset + 8, length).ToArray();
            chunks.Add((type, data));
            offset += 12 + length;
        }

        return chunks;
    }

    public static byte[] Inflate(byte[] data)
    {
        using var input = new MemoryStream(data);
        using var zlib = new ZLibStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        zlib.CopyTo(output);
        return output.ToArray();
    }

    private static byte[] BuildHeader(int width, int height, byte colorType)
    {
        var header = new byte[13];
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(0), (uint)width);
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(4), (uint)height);
        header[8] = 8;
        header[9] = colorType;
        return header;
    }

    private static byte[] Filter(int width, int height, int channels, byte filter, byte[] pixels)
    {
        var stride = width * channels;
        var scanlines = new byte[(stride + 1) * height];
        var previous = new byte[stride];

        for (var y = 0; y < height; y++)
        {
            var rowStart = y * (stride + 1);
            scanlines[rowStart] = filter;
            var current = pixels.AsSpan(y * stride, stride);

            for (var i = 0; i < stride; i++)
            {
                var left = i >= channels ? current[i - channels] : 0;
                var above = previous[i];
                var upperLeft = i >= channels ? previous[i - channels] : 0;

                var predictor = filter switch
                {
                    0 => 0,
                    1 => left,
                    2 => above,
                    4 => Paeth(left, above, upperLeft),
                    _ => throw new NotSupportedException($"Unsupported test filter {filter}.")
                };

                scanlines[rowStart + 1 + i] = (byte)((current[i] - predictor) & 0xFF);
            }

            previous = current.ToArray();
        }

        return scanlines;
    }

    private static int Paeth(int left, int above, int upperLeft)
    {
        var prediction = left + above - upperLeft;
        var distanceLeft = Math.Abs(prediction - left);
        var distanceAbove = Math.Abs(prediction - above);
        var distanceUpperLeft = Math.Abs(prediction - upperLeft);

        if (distanceLeft <= distanceAbove && distanceLeft <= distanceUpperLeft)
        {
            return left;
        }

        return distanceAbove <= distanceUpperLeft ? above : upperLeft;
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
