using System.Text;

namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed class HttpAppDataClient(HttpClient httpClient) : IAppDataHttpClient
{
    public async Task<string> GetTextAsync(
        Uri url,
        IReadOnlyDictionary<string, string> headers,
        long maxBytes,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);

        foreach (var (name, value) in headers)
        {
            request.Headers.TryAddWithoutValidation(name, value);
        }

        using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var buffer = new byte[16 * 1024];
        var builder = new StringBuilder();
        long total = 0;
        int read;

        while ((read = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            total += read;

            if (total > maxBytes)
            {
                throw new InvalidOperationException("The data source response exceeded the allowed size.");
            }

            builder.Append(Encoding.UTF8.GetString(buffer, 0, read));
        }

        return builder.ToString();
    }
}
