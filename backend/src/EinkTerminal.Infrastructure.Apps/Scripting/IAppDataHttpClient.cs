namespace EinkTerminal.Infrastructure.Apps.Scripting;

public interface IAppDataHttpClient
{
    Task<string> GetTextAsync(
        Uri url,
        IReadOnlyDictionary<string, string> headers,
        long maxBytes,
        CancellationToken cancellationToken);
}
