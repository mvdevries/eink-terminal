using EinkTerminal.Infrastructure.Apps.Scripting;

namespace EinkTerminal.Apps.UnitTests.Support;

public sealed class FakeAppDataHttpClient(string response) : IAppDataHttpClient
{
    private readonly Queue<AppDataResponse> _responses = new();

    public List<Uri> Requests { get; } = [];

    public List<IReadOnlyDictionary<string, string>> Headers { get; } = [];

    public List<AppDataRequest> SentRequests { get; } = [];

    public FakeAppDataHttpClient Responds(int status, string body, IReadOnlyDictionary<string, string>? headers = null)
    {
        _responses.Enqueue(new AppDataResponse(status, headers ?? new Dictionary<string, string>(), body));
        return this;
    }

    public Task<string> GetTextAsync(
        Uri url,
        IReadOnlyDictionary<string, string> headers,
        long maxBytes,
        CancellationToken cancellationToken)
    {
        Requests.Add(url);
        Headers.Add(headers);
        return Task.FromResult(response);
    }

    public Task<AppDataResponse> SendAsync(
        AppDataRequest request,
        long maxBytes,
        CancellationToken cancellationToken)
    {
        Requests.Add(request.Url);
        Headers.Add(request.Headers);
        SentRequests.Add(request);
        var next = _responses.Count > 0
            ? _responses.Dequeue()
            : new AppDataResponse(200, new Dictionary<string, string>(), response);
        return Task.FromResult(next);
    }
}
