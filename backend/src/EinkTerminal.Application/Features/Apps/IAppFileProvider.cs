namespace EinkTerminal.Application.Features.Apps;

public interface IAppFileProvider
{
    AppFileResult? Resolve(string slug, string relativePath);
}

public sealed record AppFileResult(string AbsolutePath, string ContentType);
