using EinkTerminal.Infrastructure.Apps.Scripting;

namespace EinkTerminal.Apps.UnitTests.Support;

public sealed class FakeAppDataHttpClient(string response) : IAppDataHttpClient
{
    public List<Uri> Requests { get; } = [];

    public Task<string> GetTextAsync(Uri url, long maxBytes, CancellationToken cancellationToken)
    {
        Requests.Add(url);
        return Task.FromResult(response);
    }
}
