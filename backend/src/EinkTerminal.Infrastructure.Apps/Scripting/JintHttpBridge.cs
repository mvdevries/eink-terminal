namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed class JintHttpBridge(
    IAppDataHttpClient httpClient,
    IReadOnlyCollection<string> globalAllowedHosts,
    IReadOnlyCollection<string> appAllowedHosts,
    long maxResponseBytes,
    CancellationToken cancellationToken)
{
    public string GetText(string url, string headersJson)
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

        var headers = AppDataHeaders.Parse(headersJson);

        return httpClient.GetTextAsync(uri, headers, maxResponseBytes, cancellationToken).GetAwaiter().GetResult();
    }

    private bool IsAllowed(string host) =>
        MatchesAny(host, globalAllowedHosts)
        && (appAllowedHosts.Count == 0 || MatchesAny(host, appAllowedHosts));

    private static bool MatchesAny(string host, IReadOnlyCollection<string> hosts)
    {
        foreach (var allowed in hosts)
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
