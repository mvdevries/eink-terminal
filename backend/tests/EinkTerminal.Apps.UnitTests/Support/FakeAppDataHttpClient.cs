using EinkTerminal.Infrastructure.Apps.Scripting;

namespace EinkTerminal.Apps.UnitTests.Support;

public sealed class FakeAppDataHttpClient(string response) : IAppDataHttpClient
{
    public List<Uri> Requests { get; } = [];

    public List<IReadOnlyDictionary<string, string>> Headers { get; } = [];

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
}
