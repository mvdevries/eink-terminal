using System.Net.Http.Headers;
using System.Text;

namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed class HttpAppDataClient(HttpClient httpClient) : IAppDataHttpClient
{
    private const string ContentTypeHeader = "Content-Type";
    private const string DefaultBodyContentType = "application/json";

    public async Task<string> GetTextAsync(
        Uri url,
        IReadOnlyDictionary<string, string> headers,
        long maxBytes,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        AddRequestHeaders(request, headers);

        using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await ReadBodyAsync(response, maxBytes, cancellationToken);
    }

    public async Task<AppDataResponse> SendAsync(
        AppDataRequest request,
        long maxBytes,
        CancellationToken cancellationToken)
    {
        using var message = new HttpRequestMessage(request.Method, request.Url);
        AddRequestHeaders(message, request.Headers);
        AddRequestBody(message, request);

        using var response = await httpClient.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        var body = await ReadBodyAsync(response, maxBytes, cancellationToken);

        return new AppDataResponse((int)response.StatusCode, CollectResponseHeaders(response), body);
    }

    private static void AddRequestHeaders(HttpRequestMessage request, IReadOnlyDictionary<string, string> headers)
    {
        foreach (var (name, value) in headers)
        {
            if (!IsContentType(name))
            {
                request.Headers.TryAddWithoutValidation(name, value);
            }
        }
    }

    private static void AddRequestBody(HttpRequestMessage message, AppDataRequest request)
    {
        if (request.Body is null)
        {
            return;
        }

        message.Content = new StringContent(request.Body, Encoding.UTF8);
        message.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(ContentTypeOf(request.Headers));
    }

    private static string ContentTypeOf(IReadOnlyDictionary<string, string> headers)
    {
        foreach (var (name, value) in headers)
        {
            if (IsContentType(name) && MediaTypeHeaderValue.TryParse(value, out _))
            {
                return value;
            }
        }

        return DefaultBodyContentType;
    }

    private static bool IsContentType(string name) =>
        string.Equals(name, ContentTypeHeader, StringComparison.OrdinalIgnoreCase);

    private static Dictionary<string, string> CollectResponseHeaders(HttpResponseMessage response)
    {
        var headers = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var (name, values) in response.Headers.Concat(response.Content.Headers))
        {
            headers[name.ToLowerInvariant()] = string.Join(", ", values);
        }

        return headers;
    }

    private static async Task<string> ReadBodyAsync(
        HttpResponseMessage response,
        long maxBytes,
        CancellationToken cancellationToken)
    {
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var buffer = new byte[16 * 1024];
        using var collected = new MemoryStream();
        long total = 0;
        int read;

        while ((read = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            total += read;

            if (total > maxBytes)
            {
                throw new InvalidOperationException("The data source response exceeded the allowed size.");
            }

            collected.Write(buffer, 0, read);
        }

        return Encoding.UTF8.GetString(collected.GetBuffer(), 0, (int)collected.Length);
    }
}
