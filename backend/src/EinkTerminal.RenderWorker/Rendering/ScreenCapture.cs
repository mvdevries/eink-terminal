namespace EinkTerminal.RenderWorker.Rendering;

public sealed record ScreenCapture(byte[] Screenshot, byte[]? DitherMaskScreenshot);
