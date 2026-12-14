using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Infrastructure.Apps.Scripting;

namespace EinkTerminal.Apps.UnitTests;

public sealed class JintHttpBridgeHostAllowlistTests
{
    private static readonly string[] AllowedHosts = ["example.com"];
    private static readonly string[] NoAppHosts = [];
    private static readonly string[] NoServerHosts = [];

    [Test]
    [DisplayName("given a bypass url when fetched then the host is rejected")]
    [Arguments("https://example.com.evil.com/x")]
    [Arguments("https://notexample.com/x")]
    [Arguments("https://evilexample.com/x")]
    [Arguments("https://example.com@evil.com/x")]
    [Arguments("https://example.com:pass@evil.com/x")]
    [Arguments("https://evil.com/example.com")]
    [Arguments("https://evil.com/?host=example.com")]
    [Arguments("https://evil.com#example.com")]
    [Arguments("https://example.com.evil.com./x")]
    [Arguments("https://EXAMPLE.COM.EVIL.COM/x")]
    [Arguments("https://example.com./x")]
    [Arguments("https://example.comevil.com/x")]
    [Arguments("https://evil.com\\@example.com/x")]
    [Arguments("ftp://example.com/x")]
    [Arguments("//example.com/x")]
    [Arguments("example.com")]
    public async Task GivenABypassUrlWhenFetchedThenTheHostIsRejected(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, AllowedHosts, NoAppHosts, 1024, CancellationToken.None);

        await Assert.That(() => bridge.GetText(url, "{}")).Throws<AppDataHostException>();
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given an exact or subdomain url when fetched then the request is sent")]
    [Arguments("https://example.com/x")]
    [Arguments("https://EXAMPLE.com/x")]
    [Arguments("https://api.example.com/x")]
    [Arguments("https://a.b.example.com/x")]
    [Arguments("http://example.com:8080/x")]
    public async Task GivenAnExactOrSubdomainUrlWhenFetchedThenTheRequestIsSent(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, AllowedHosts, NoAppHosts, 1024, CancellationToken.None);

        bridge.GetText(url, "{}");

        await Assert.That(http.Requests.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given an app allowlist when fetching outside it then the host is rejected")]
    [Arguments("https://evil.com/x")]
    [Arguments("https://example.com.evil.com/x")]
    [Arguments("https://notapi.example.com/x")]
    [Arguments("https://other.example.com/x")]
    public async Task GivenAnAppAllowlistWhenFetchingOutsideItThenTheHostIsRejected(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, ["example.com"], ["api.example.com"], 1024, CancellationToken.None);

        await Assert.That(() => bridge.GetText(url, "{}")).Throws<AppDataHostException>();
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given both allowlists when fetching a host inside both then the request is sent")]
    public async Task GivenBothAllowlistsWhenFetchingAHostInsideBothThenTheRequestIsSent()
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, ["example.com"], ["api.example.com"], 1024, CancellationToken.None);

        bridge.GetText("https://api.example.com/x", "{}");

        await Assert.That(http.Requests.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given an app host outside the server allowlist when fetching it then the host is rejected")]
    public async Task GivenAnAppHostOutsideTheServerAllowlistWhenFetchingItThenTheHostIsRejected()
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, ["api.example.com"], ["api.other.com"], 1024, CancellationToken.None);

        await Assert.That(() => bridge.GetText("https://api.other.com/x", "{}")).Throws<AppDataHostException>();
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given only an app allowlist when fetching inside it then the request is sent")]
    [Arguments("https://adventofcode.com/2026/x")]
    [Arguments("https://api.adventofcode.com/x")]
    public async Task GivenOnlyAnAppAllowlistWhenFetchingInsideItThenTheRequestIsSent(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, NoServerHosts, ["adventofcode.com"], 1024, CancellationToken.None);

        bridge.GetText(url, "{}");

        await Assert.That(http.Requests.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given only an app allowlist when fetching outside it then the host is rejected")]
    [Arguments("https://evil.com/x")]
    [Arguments("https://adventofcode.com.evil.com/x")]
    public async Task GivenOnlyAnAppAllowlistWhenFetchingOutsideItThenTheHostIsRejected(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, NoServerHosts, ["adventofcode.com"], 1024, CancellationToken.None);

        await Assert.That(() => bridge.GetText(url, "{}")).Throws<AppDataHostException>();
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given no allowlist at all when fetching then the host is rejected")]
    public async Task GivenNoAllowlistAtAllWhenFetchingThenTheHostIsRejected()
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, NoServerHosts, NoAppHosts, 1024, CancellationToken.None);

        await Assert.That(() => bridge.GetText("https://example.com/x", "{}")).Throws<AppDataHostException>();
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }
}
