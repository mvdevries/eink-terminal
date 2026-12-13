using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using EinkTerminal.DeviceSimulator.Device;

namespace EinkTerminal.DeviceSimulator.Server;

public sealed class TrmnlServerClient(IHttpClientFactory httpClientFactory, RequestLog requestLog, TimeProvider timeProvider)
{
    public const string HttpClientName = "trmnl-server";
    public const int MaxDownloadBytes = 1024 * 1024;
    public const string TimeoutFailure = "The request timed out.";
    public const string TooLargeFailure = "The response is too large.";
    public const string InvalidJsonFailure = "The response is not valid JSON.";

    private const string JsonContentType = "application/json";
    private static readonly JsonSerializerOptions ResponseJson = new(JsonSerializerDefaults.Web);

    public Task<ServerReply<SetupResponse>> SetupAsync(DeviceState state, CancellationToken cancellationToken) =>
        GetJsonAsync<SetupResponse>(
            ServerUri.Combine(state.Settings.ServerUrl, ServerUri.SetupPath),
            FirmwareHeaders.ForSetup(state),
            cancellationToken);

    public Task<ServerReply<DisplayResponse>> DisplayAsync(DeviceState state, WakeReason reason, CancellationToken cancellationToken) =>
        GetJsonAsync<DisplayResponse>(
            ServerUri.Combine(state.Settings.ServerUrl, ServerUri.DisplayPath),
            FirmwareHeaders.ForDisplay(state, reason),
            cancellationToken);

    public async Task<int> SendLogAsync(DeviceState state, LogPayloadEntry entry, CancellationToken cancellationToken)
    {
        var body = JsonSerializer.Serialize(new LogPayload([entry]));
        var uri = ServerUri.Combine(state.Settings.ServerUrl, ServerUri.LogPath);
        using var request = CreateRequest(HttpMethod.Post, uri, FirmwareHeaders.ForLog(state));
        request.Content = new StringContent(body, Encoding.UTF8, JsonContentType);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue(JsonContentType);

        var outcome = await SendAsync<string>(request, ReadTextAsync, cancellationToken);
        Record(request, FirmwareHeaders.ForLog(state), body, outcome.StatusCode, outcome.Content, outcome.Failure);
        return outcome.StatusCode;
    }

    public async Task<ImageDownload> DownloadImageAsync(Uri imageUri, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(HttpMethod.Get, imageUri, []);
        var outcome = await SendAsync<byte[]>(request, ReadBytesAsync, cancellationToken);
        var summary = outcome.Content is null ? null : $"{outcome.Content.Length} bytes, {outcome.ContentType ?? "no content type"}";
        Record(request, [], null, outcome.StatusCode, summary, outcome.Failure);
        return new ImageDownload(outcome.StatusCode, outcome.Content, outcome.ContentType, outcome.Failure);
    }

    private async Task<ServerReply<T>> GetJsonAsync<T>(
        Uri uri,
        IReadOnlyList<KeyValuePair<string, string>> headers,
        CancellationToken cancellationToken)
        where T : class
    {
        using var request = CreateRequest(HttpMethod.Get, uri, headers);
        var outcome = await SendAsync<string>(request, ReadTextAsync, cancellationToken);
        var maskedBody = outcome.Content is null ? null : SecretMasker.MaskJsonBody(outcome.Content);
        Record(request, headers, null, outcome.StatusCode, maskedBody, outcome.Failure);

        if (outcome.Failure is not null)
        {
            return new ServerReply<T>(outcome.StatusCode, null, outcome.Failure);
        }

        return ParseJson<T>(outcome.StatusCode, outcome.Content);
    }

    private static ServerReply<T> ParseJson<T>(int statusCode, string? content)
        where T : class
    {
        if (statusCode != ServerStatus.Ok)
        {
            return new ServerReply<T>(statusCode, null, null);
        }

        try
        {
            var body = JsonSerializer.Deserialize<T>(content ?? string.Empty, ResponseJson);
            return new ServerReply<T>(statusCode, body, body is null ? InvalidJsonFailure : null);
        }
        catch (JsonException)
        {
            return new ServerReply<T>(statusCode, null, InvalidJsonFailure);
        }
    }

    private async Task<SendOutcome<TContent>> SendAsync<TContent>(
        HttpRequestMessage request,
        Func<HttpContent, CancellationToken, Task<TContent?>> readContent,
        CancellationToken cancellationToken)
        where TContent : class
    {
        try
        {
            var client = httpClientFactory.CreateClient(HttpClientName);
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            var content = await readContent(response.Content, cancellationToken);
            var contentType = response.Content.Headers.ContentType?.MediaType;
            return content is null
                ? new SendOutcome<TContent>((int)response.StatusCode, null, contentType, TooLargeFailure)
                : new SendOutcome<TContent>((int)response.StatusCode, content, contentType, null);
        }
        catch (HttpRequestException exception)
        {
            return new SendOutcome<TContent>(ServerStatus.NoResponse, null, null, exception.Message);
        }
        catch (IOException exception)
        {
            return new SendOutcome<TContent>(ServerStatus.NoResponse, null, null, exception.Message);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new SendOutcome<TContent>(ServerStatus.NoResponse, null, null, TimeoutFailure);
        }
    }

    private static async Task<string?> ReadTextAsync(HttpContent content, CancellationToken cancellationToken)
    {
        var bytes = await ReadBytesAsync(content, cancellationToken);
        return bytes is null ? null : Encoding.UTF8.GetString(bytes);
    }

    private static async Task<byte[]?> ReadBytesAsync(HttpContent content, CancellationToken cancellationToken)
    {
        await using var stream = await content.ReadAsStreamAsync(cancellationToken);
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        int read;
        while ((read = await stream.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > MaxDownloadBytes)
            {
                return null;
            }

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, Uri uri, IReadOnlyList<KeyValuePair<string, string>> headers)
    {
        var request = new HttpRequestMessage(method, uri);
        request.Headers.TryAddWithoutValidation("User-Agent", FirmwareHeaders.UserAgent);
        foreach (var (name, value) in headers)
        {
            request.Headers.TryAddWithoutValidation(name, value);
        }

        return request;
    }

    private void Record(
        HttpRequestMessage request,
        IReadOnlyList<KeyValuePair<string, string>> headers,
        string? requestBody,
        int statusCode,
        string? responseBody,
        string? failure) =>
        requestLog.Add(new ExchangeRecord(
            timeProvider.GetUtcNow(),
            request.Method.Method,
            request.RequestUri?.PathAndQuery ?? string.Empty,
            statusCode,
            SecretMasker.MaskHeaders(headers),
            requestBody,
            responseBody,
            failure));

    private sealed record SendOutcome<TContent>(int StatusCode, TContent? Content, string? ContentType, string? Failure)
        where TContent : class;
}
