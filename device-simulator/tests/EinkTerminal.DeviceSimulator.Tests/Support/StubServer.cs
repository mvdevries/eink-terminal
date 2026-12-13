using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace EinkTerminal.DeviceSimulator.Tests.Support;

public sealed record RecordedRequest(string Method, string Path, IReadOnlyDictionary<string, string> Headers, string? Body)
{
    public string? Header(string name) => Headers.GetValueOrDefault(name);
}

public sealed class StubServer : HttpMessageHandler
{
    public const string ServerUrl = "http://localhost:4304";
    public const string ApiKey = "test-api-key-0001";
    public const string FriendlyId = "ABC123";
    public const string PendingFilename = "pending-0001";
    public const string ContentFilename = "screen-0001";
    public const int PendingRefreshRate = 300;

    private readonly ConcurrentQueue<RecordedRequest> _requests = new();

    public Func<HttpResponseMessage> Setup { get; set; } = () => SetupReply();

    public Func<HttpResponseMessage> Display { get; set; } = () => DisplayReply(PendingFilename, PendingRefreshRate);

    public Func<HttpResponseMessage> Image { get; set; } = () => PngReply(TestImages.TwoBitPng());

    public IReadOnlyList<RecordedRequest> Requests => _requests.ToList();

    public IReadOnlyList<RecordedRequest> RequestsTo(string path) =>
        _requests.Where(request => request.Path == path).ToList();

    public static string ImageUrl(string filename) => $"{ServerUrl}/api/images/{filename}.png";

    public static HttpResponseMessage SetupReply() => Json(HttpStatusCode.OK, new Dictionary<string, object?>
    {
        ["status"] = 200,
        ["api_key"] = ApiKey,
        ["friendly_id"] = FriendlyId,
        ["image_url"] = ImageUrl(PendingFilename),
        ["message"] = "Device registered, waiting to be claimed.",
    });

    public static HttpResponseMessage DisplayReply(string filename, int refreshRate, bool resetFirmware = false) =>
        Json(HttpStatusCode.OK, new Dictionary<string, object?>
        {
            ["status"] = 0,
            ["image_url"] = ImageUrl(filename),
            ["filename"] = filename,
            ["refresh_rate"] = refreshRate,
            ["reset_firmware"] = resetFirmware,
            ["update_firmware"] = false,
            ["firmware_url"] = null,
            ["special_function"] = "none",
        });

    public static HttpResponseMessage Status(HttpStatusCode statusCode) => new(statusCode);

    public static HttpResponseMessage PngReply(byte[] content)
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(content) };
        response.Content.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        return response;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        _requests.Enqueue(new RecordedRequest(request.Method.Method, path, ReadHeaders(request), body));
        return Route(path);
    }

    private HttpResponseMessage Route(string path) => path switch
    {
        "/api/setup" => Setup(),
        "/api/display" => Display(),
        "/api/log" => Status(HttpStatusCode.NoContent),
        _ when path.StartsWith("/api/images/", StringComparison.Ordinal) => Image(),
        _ => Status(HttpStatusCode.NotFound),
    };

    private static Dictionary<string, string> ReadHeaders(HttpRequestMessage request)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, values) in request.Headers.NonValidated)
        {
            headers[name] = values.ToString();
        }

        return headers;
    }

    private static HttpResponseMessage Json(HttpStatusCode statusCode, object body) => new(statusCode)
    {
        Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"),
    };
}

public sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
{
    public HttpClient CreateClient(string name) => new(handler, disposeHandler: false);
}
