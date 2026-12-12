using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Api.Endpoints.Device;

public static class DeviceRequestReader
{
    public const int MaxBodyBytes = 256 * 1024;

    public static DeviceHeaders ReadHeaders(HttpRequest request) => DeviceHeaders.From(
        request.Headers.Select(header => new KeyValuePair<string, string?>(header.Key, header.Value.FirstOrDefault())));

    public static DeviceRequest ReadRequest(HttpRequest request, ReadOnlyMemory<byte> body) =>
        new(request.Method, request.Path.Value ?? string.Empty, body, ReadHeaders(request));

    public static async Task<byte[]?> ReadBodyAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int read;
        while ((read = await request.Body.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > MaxBodyBytes)
            {
                return null;
            }

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }
}
