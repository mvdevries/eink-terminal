namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed class JintHttpBridge(
    IAppDataHttpClient httpClient,
    IReadOnlyCollection<string> allowedHosts,
    long maxResponseBytes,
    CancellationToken cancellationToken)
{
    public string GetText(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            throw new AppDataHostException(url);
        }

        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new AppDataHostException(uri.Host);
        }

        if (!IsAllowed(uri.Host))
        {
            throw new AppDataHostException(uri.Host);
        }

        return httpClient.GetTextAsync(uri, maxResponseBytes, cancellationToken).GetAwaiter().GetResult();
    }

    private bool IsAllowed(string host)
    {
        foreach (var allowed in allowedHosts)
        {
            if (string.Equals(host, allowed, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (host.EndsWith("." + allowed, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
