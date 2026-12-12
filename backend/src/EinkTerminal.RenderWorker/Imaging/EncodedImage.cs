namespace EinkTerminal.RenderWorker.Imaging;

public sealed record EncodedImage(byte[] Bytes, int BitDepth, bool WithinSizeLimit);
