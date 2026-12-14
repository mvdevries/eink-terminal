using System.Buffers.Binary;
using EinkTerminal.RenderWorker.Imaging;
using EinkTerminal.RenderWorker.UnitTests.Support;

namespace EinkTerminal.RenderWorker.UnitTests.Imaging;

public sealed class GrayscalePngEncoderTests
{
    [Test]
    [DisplayName("given a two bit image when encoding then it starts with the png signature")]
    public async Task GivenATwoBitImageWhenEncodingThenItStartsWithThePngSignature()
    {
        var image = new IndexedImage(4, 2, 2, new byte[] { 0, 1, 2, 3, 3, 2, 1, 0 });

        var png = GrayscalePngEncoder.Encode(image);

        await Assert.That(png.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })).IsTrue();
    }

    [Test]
    [DisplayName("given a two bit image when encoding then the header declares grayscale two bit")]
    public async Task GivenATwoBitImageWhenEncodingThenTheHeaderDeclaresGrayscaleTwoBit()
    {
        var image = new IndexedImage(4, 2, 2, new byte[] { 0, 1, 2, 3, 3, 2, 1, 0 });

        var png = GrayscalePngEncoder.Encode(image);
        var header = TestPng.ReadChunks(png).Single(chunk => chunk.Type == "IHDR").Data;

        await Assert.That((int)BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(0, 4))).IsEqualTo(4);
        await Assert.That((int)BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(4, 4))).IsEqualTo(2);
        await Assert.That(header[8]).IsEqualTo((byte)2);
        await Assert.That(header[9]).IsEqualTo((byte)0);
        await Assert.That(header[12]).IsEqualTo((byte)0);
    }

    [Test]
    [DisplayName("given a one bit image when encoding then the idat inflates to packed scanlines")]
    public async Task GivenAOneBitImageWhenEncodingThenTheIdatInflatesToPackedScanlines()
    {
        var image = new IndexedImage(8, 1, 1, new byte[] { 1, 0, 1, 0, 1, 0, 1, 0 });

        var png = GrayscalePngEncoder.Encode(image);
        var idat = TestPng.ReadChunks(png).Single(chunk => chunk.Type == "IDAT").Data;
        var raw = TestPng.Inflate(idat);

        await Assert.That(raw.Length).IsEqualTo(2);
        await Assert.That(raw[0]).IsEqualTo((byte)0);
        await Assert.That(raw[1]).IsEqualTo((byte)0b10101010);
    }

    [Test]
    [DisplayName("given an encoded image when reading chunks then it ends with iend")]
    public async Task GivenAnEncodedImageWhenReadingChunksThenItEndsWithIend()
    {
        var image = new IndexedImage(2, 2, 2, new byte[] { 0, 3, 3, 0 });

        var png = GrayscalePngEncoder.Encode(image);
        var chunks = TestPng.ReadChunks(png);

        await Assert.That(chunks[^1].Type).IsEqualTo("IEND");
        await Assert.That(chunks[^1].Data.Length).IsEqualTo(0);
    }
}
