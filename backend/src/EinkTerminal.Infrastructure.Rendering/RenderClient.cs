using System.Globalization;
using System.Net.Http.Json;
using EinkTerminal.Application.Ports;
using EinkTerminal.RenderWorker.Contracts;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class RenderClientException(string message) : Exception(message);

public sealed class RenderClient(HttpClient httpClient) : IRenderClient
{
    public async Task<RenderedImage> RenderAsync(Uri url, int width, int height, CancellationToken cancellationToken)
    {
        var request = new RenderRequest(url.ToString(), width, height);
        using var response = await httpClient.PostAsJsonAsync(RenderContract.RenderPath, request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new RenderClientException($"Render worker responded with status {(int)response.StatusCode}.");
        }

        var contentType = response.Content.Headers.ContentType?.MediaType;
        if (!string.Equals(contentType, RenderContract.ImageContentType, StringComparison.OrdinalIgnoreCase))
        {
            throw new RenderClientException($"Render worker returned unexpected content type '{contentType}'.");
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        if (bytes.Length == 0 || bytes.Length > RenderContract.MaxImageBytes)
        {
            throw new RenderClientException($"Render worker returned {bytes.Length} bytes, outside the allowed range.");
        }

        return new RenderedImage(bytes, ReadDuration(response));
    }

    private static int ReadDuration(HttpResponseMessage response) =>
        response.Headers.TryGetValues(RenderContract.DurationHeader, out var values)
            && int.TryParse(values.FirstOrDefault(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var duration)
            ? duration
            : 0;
}
