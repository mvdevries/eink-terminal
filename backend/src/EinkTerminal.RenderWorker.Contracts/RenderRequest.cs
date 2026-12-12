namespace EinkTerminal.RenderWorker.Contracts;

public sealed record RenderRequest(string Url, int Width, int Height);
