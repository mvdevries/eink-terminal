using System.Buffers.Binary;
using System.IO.Compression;

namespace EinkTerminal.RenderWorker.Imaging;

public static class PngImageDecoder
{
    private const int SignatureLength = 8;

    public static GrayscaleImage Decode(ReadOnlySpan<byte> png)
    {
        EnsureSignature(png);
        var header = ReadHeader(png);
        var compressed = CollectImageData(png);
        var raw = Inflate(compressed);
        var pixels = Unfilter(raw, header);
        return ToGrayscale(pixels, header);
    }

    private static void EnsureSignature(ReadOnlySpan<byte> png)
    {
        if (png.Length < SignatureLength || !png[..SignatureLength].SequenceEqual(PngChunkWriter.Signature))
        {
            throw new InvalidDataException("The input is not a PNG image.");
        }
    }

    private static PngHeader ReadHeader(ReadOnlySpan<byte> png)
    {
        var offset = SignatureLength;
        var length = (int)BinaryPrimitives.ReadUInt32BigEndian(png.Slice(offset, 4));
        var type = ReadType(png, offset + 4);
        if (type != "IHDR" || length != 13)
        {
            throw new InvalidDataException("The PNG is missing a valid IHDR chunk.");
        }

        var data = png.Slice(offset + 8, 13);
        var width = (int)BinaryPrimitives.ReadUInt32BigEndian(data[..4]);
        var height = (int)BinaryPrimitives.ReadUInt32BigEndian(data.Slice(4, 4));
        int bitDepth = data[8];
        int colorType = data[9];
        int interlace = data[12];

        if (bitDepth != 8)
        {
            throw new NotSupportedException($"Unsupported PNG bit depth {bitDepth}.");
        }

        if (interlace != 0)
        {
            throw new NotSupportedException("Interlaced PNG images are not supported.");
        }

        return new PngHeader(width, height, colorType, ChannelsFor(colorType));
    }

    private static int ChannelsFor(int colorType) => colorType switch
    {
        0 => 1,
        2 => 3,
        4 => 2,
        6 => 4,
        _ => throw new NotSupportedException($"Unsupported PNG color type {colorType}.")
    };

    private static byte[] CollectImageData(ReadOnlySpan<byte> png)
    {
        using var buffer = new MemoryStream();
        var offset = SignatureLength;

        while (offset + 12 <= png.Length)
        {
            var length = (int)BinaryPrimitives.ReadUInt32BigEndian(png.Slice(offset, 4));
            var type = ReadType(png, offset + 4);
            var dataStart = offset + 8;

            if (type == "IDAT")
            {
                buffer.Write(png.Slice(dataStart, length));
            }

            if (type == "IEND")
            {
                break;
            }

            offset = dataStart + length + 4;
        }

        return buffer.ToArray();
    }

    private static string ReadType(ReadOnlySpan<byte> png, int offset)
    {
        Span<char> type = stackalloc char[4];
        for (var i = 0; i < 4; i++)
        {
            type[i] = (char)png[offset + i];
        }

        return new string(type);
    }

    private static byte[] Inflate(byte[] data)
    {
        using var input = new MemoryStream(data);
        using var zlib = new ZLibStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        zlib.CopyTo(output);
        return output.ToArray();
    }

    private static byte[] Unfilter(byte[] raw, PngHeader header)
    {
        var bytesPerPixel = header.Channels;
        var stride = header.Width * bytesPerPixel;
        var output = new byte[stride * header.Height];
        var previous = new byte[stride];
        var inputPosition = 0;

        for (var y = 0; y < header.Height; y++)
        {
            int filter = raw[inputPosition++];
            var current = new byte[stride];
            Array.Copy(raw, inputPosition, current, 0, stride);
            inputPosition += stride;

            ReconstructRow(filter, current, previous, bytesPerPixel);
            Array.Copy(current, 0, output, y * stride, stride);
            previous = current;
        }

        return output;
    }

    private static void ReconstructRow(int filter, byte[] current, byte[] previous, int bytesPerPixel)
    {
        for (var i = 0; i < current.Length; i++)
        {
            var left = i >= bytesPerPixel ? current[i - bytesPerPixel] : 0;
            var above = previous[i];
            var upperLeft = i >= bytesPerPixel ? previous[i - bytesPerPixel] : 0;

            var reconstructed = filter switch
            {
                0 => current[i],
                1 => current[i] + left,
                2 => current[i] + above,
                3 => current[i] + ((left + above) / 2),
                4 => current[i] + Paeth(left, above, upperLeft),
                _ => throw new NotSupportedException($"Unsupported PNG filter {filter}.")
            };

            current[i] = (byte)(reconstructed & 0xFF);
        }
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

    private static GrayscaleImage ToGrayscale(byte[] pixels, PngHeader header)
    {
        var samples = new byte[header.Width * header.Height];
        var channels = header.Channels;

        for (var pixel = 0; pixel < samples.Length; pixel++)
        {
            var baseIndex = pixel * channels;
            samples[pixel] = header.ColorType switch
            {
                0 or 4 => pixels[baseIndex],
                2 or 6 => Luminance(pixels[baseIndex], pixels[baseIndex + 1], pixels[baseIndex + 2]),
                _ => throw new NotSupportedException($"Unsupported PNG color type {header.ColorType}.")
            };
        }

        return new GrayscaleImage(header.Width, header.Height, samples);
    }

    private static byte Luminance(byte red, byte green, byte blue) =>
        (byte)(((red * 299) + (green * 587) + (blue * 114)) / 1000);

    private readonly record struct PngHeader(int Width, int Height, int ColorType, int Channels);
}
