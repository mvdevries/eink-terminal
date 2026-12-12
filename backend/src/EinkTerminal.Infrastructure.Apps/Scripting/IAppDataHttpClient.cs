namespace EinkTerminal.Infrastructure.Apps.Scripting;

public interface IAppDataHttpClient
{
    Task<string> GetTextAsync(Uri url, long maxBytes, CancellationToken cancellationToken);
}
