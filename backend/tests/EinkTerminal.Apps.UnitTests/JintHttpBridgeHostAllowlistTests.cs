using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Infrastructure.Apps.Scripting;

namespace EinkTerminal.Apps.UnitTests;

public sealed class JintHttpBridgeHostAllowlistTests
{
    private static readonly string[] AllowedHosts = ["example.com"];
    private static readonly string[] NoAppHosts = [];
    private static readonly string[] NoServerHosts = [];

    [Test]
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
    public async Task given_a_bypass_url_when_fetched_then_the_host_is_rejected(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, AllowedHosts, NoAppHosts, 1024, CancellationToken.None);

        await Assert.That(() => bridge.GetText(url, "{}")).Throws<AppDataHostException>();
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }

    [Test]
    [Arguments("https://example.com/x")]
    [Arguments("https://EXAMPLE.com/x")]
    [Arguments("https://api.example.com/x")]
    [Arguments("https://a.b.example.com/x")]
    [Arguments("http://example.com:8080/x")]
    public async Task given_an_exact_or_subdomain_url_when_fetched_then_the_request_is_sent(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, AllowedHosts, NoAppHosts, 1024, CancellationToken.None);

        bridge.GetText(url, "{}");

        await Assert.That(http.Requests.Count).IsEqualTo(1);
    }

    [Test]
    [Arguments("https://evil.com/x")]
    [Arguments("https://example.com.evil.com/x")]
    [Arguments("https://notapi.example.com/x")]
    public async Task given_an_app_allowlist_when_fetching_outside_it_then_the_host_is_rejected(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, ["example.com"], ["api.example.com"], 1024, CancellationToken.None);

        await Assert.That(() => bridge.GetText(url, "{}")).Throws<AppDataHostException>();
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }

    [Test]
    [Arguments("https://adventofcode.com/2026/x")]
    [Arguments("https://api.adventofcode.com/x")]
    public async Task given_only_an_app_allowlist_when_fetching_inside_it_then_the_request_is_sent(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, NoServerHosts, ["adventofcode.com"], 1024, CancellationToken.None);

        bridge.GetText(url, "{}");

        await Assert.That(http.Requests.Count).IsEqualTo(1);
    }

    [Test]
    [Arguments("https://evil.com/x")]
    [Arguments("https://adventofcode.com.evil.com/x")]
    public async Task given_only_an_app_allowlist_when_fetching_outside_it_then_the_host_is_rejected(string url)
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, NoServerHosts, ["adventofcode.com"], 1024, CancellationToken.None);

        await Assert.That(() => bridge.GetText(url, "{}")).Throws<AppDataHostException>();
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }

    [Test]
    public async Task given_no_allowlist_at_all_when_fetching_then_the_host_is_rejected()
    {
        var http = new FakeAppDataHttpClient("{}");
        var bridge = new JintHttpBridge(http, NoServerHosts, NoAppHosts, 1024, CancellationToken.None);

        await Assert.That(() => bridge.GetText("https://example.com/x", "{}")).Throws<AppDataHostException>();
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }
}
