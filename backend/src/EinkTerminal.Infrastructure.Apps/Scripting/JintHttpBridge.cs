using System.Text;
using System.Text.Json;

namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed class JintHttpBridge(
    IAppDataHttpClient httpClient,
    IReadOnlyCollection<string> globalAllowedHosts,
    IReadOnlyCollection<string> appAllowedHosts,
    long maxResponseBytes,
    CancellationToken cancellationToken,
    long maxRequestBodyBytes = JintHttpBridge.DefaultMaxRequestBodyBytes)
{
    public const long DefaultMaxRequestBodyBytes = 64 * 1024;

    private static readonly HttpMethod[] SupportedMethods = [HttpMethod.Get, HttpMethod.Post];

    public string GetText(string url, string headersJson)
    {
        var uri = AllowedUri(url);
        var headers = AppDataHeaders.Parse(headersJson);

        return httpClient.GetTextAsync(uri, headers, maxResponseBytes, cancellationToken).GetAwaiter().GetResult();
    }

    public string Request(string method, string url, string headersJson, string? body)
    {
        var httpMethod = SupportedMethod(method);
        var uri = AllowedUri(url);
        var headers = AppDataHeaders.Parse(headersJson);
        EnsureBodyFits(body);

        var request = new AppDataRequest(httpMethod, uri, headers, body);
        var response = httpClient.SendAsync(request, maxResponseBytes, cancellationToken).GetAwaiter().GetResult();

        return SerializeResponse(response);
    }

    private static HttpMethod SupportedMethod(string method)
    {
        foreach (var supported in SupportedMethods)
        {
            if (string.Equals(supported.Method, method, StringComparison.OrdinalIgnoreCase))
            {
                return supported;
            }
        }

        throw new InvalidOperationException("The data script used an unsupported HTTP method.");
    }

    private void EnsureBodyFits(string? body)
    {
        if (body is not null && Encoding.UTF8.GetByteCount(body) > maxRequestBodyBytes)
        {
            throw new InvalidOperationException("The data script request body exceeded the allowed size.");
        }
    }

    private static string SerializeResponse(AppDataResponse response) =>
        JsonSerializer.Serialize(new
        {
            status = response.Status,
            headers = response.Headers,
            body = response.Body,
        });

    private Uri AllowedUri(string url)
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

        return uri;
    }

    private bool IsAllowed(string host) =>
        PassesServerAllowlist(host) && PassesAppAllowlist(host) && HasAnyAllowlist();

    private bool PassesServerAllowlist(string host) =>
        globalAllowedHosts.Count == 0 || MatchesAny(host, globalAllowedHosts);

    private bool PassesAppAllowlist(string host) =>
        appAllowedHosts.Count == 0 || MatchesAny(host, appAllowedHosts);

    private bool HasAnyAllowlist() => globalAllowedHosts.Count > 0 || appAllowedHosts.Count > 0;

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
