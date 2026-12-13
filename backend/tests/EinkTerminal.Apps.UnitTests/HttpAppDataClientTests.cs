using System.Net;
using System.Text;
using EinkTerminal.Infrastructure.Apps.Scripting;

namespace EinkTerminal.Apps.UnitTests;

public sealed class HttpAppDataClientTests
{
    private static readonly Uri Url = new("https://api.example.com/rpc");

    [Test]
    public async Task given_a_conflict_response_when_sent_then_status_headers_and_body_are_returned()
    {
        var handler = new RecordingHandler(HttpStatusCode.Conflict, "conflict", ("X-Session-Id", "abc"));
        var client = new HttpAppDataClient(new HttpClient(handler));

        var response = await client.SendAsync(Post("{}"), 1024, CancellationToken.None);

        await Assert.That(response.Status).IsEqualTo(409);
        await Assert.That(response.Headers["x-session-id"]).IsEqualTo("abc");
        await Assert.That(response.Body).IsEqualTo("conflict");
    }

    [Test]
    public async Task given_a_body_without_content_type_when_sent_then_it_goes_out_as_json()
    {
        var handler = new RecordingHandler(HttpStatusCode.OK, "{}");
        var client = new HttpAppDataClient(new HttpClient(handler));

        await client.SendAsync(Post("{\"a\":1}"), 1024, CancellationToken.None);

        await Assert.That(handler.Method).IsEqualTo(HttpMethod.Post);
        await Assert.That(handler.Body).IsEqualTo("{\"a\":1}");
        await Assert.That(handler.ContentType).IsEqualTo("application/json");
    }

    [Test]
    public async Task given_a_content_type_header_when_sent_then_it_is_used_for_the_body()
    {
        var handler = new RecordingHandler(HttpStatusCode.OK, "{}");
        var client = new HttpAppDataClient(new HttpClient(handler));
        var headers = new Dictionary<string, string> { ["Content-Type"] = "text/plain", ["X-Token"] = "t" };

        await client.SendAsync(new AppDataRequest(HttpMethod.Post, Url, headers, "hi"), 1024, CancellationToken.None);

        await Assert.That(handler.ContentType).IsEqualTo("text/plain");
        await Assert.That(handler.RequestHeader("X-Token")).IsEqualTo("t");
    }

    [Test]
    public async Task given_a_response_above_the_limit_when_sent_then_it_fails()
    {
        var handler = new RecordingHandler(HttpStatusCode.OK, "0123456789");
        var client = new HttpAppDataClient(new HttpClient(handler));

        await Assert.That(() => client.SendAsync(Post("{}"), 4, CancellationToken.None)).Throws<InvalidOperationException>();
    }

    private static AppDataRequest Post(string body) =>
        new(HttpMethod.Post, Url, new Dictionary<string, string>(), body);

    private sealed class RecordingHandler(HttpStatusCode status, string body, params (string Name, string Value)[] headers)
        : HttpMessageHandler
    {
        private HttpRequestMessage? _request;

        public HttpMethod? Method => _request?.Method;

        public string? Body { get; private set; }

        public string? ContentType { get; private set; }

        public string? RequestHeader(string name) =>
            _request is not null && _request.Headers.TryGetValues(name, out var values) ? string.Join(", ", values) : null;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            _request = request;
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            ContentType = request.Content?.Headers.ContentType?.MediaType;

            var response = new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8) };
            foreach (var (name, value) in headers)
            {
                response.Headers.TryAddWithoutValidation(name, value);
            }

            return response;
        }
    }
}
