using System.Text.Json;
using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Infrastructure.Apps.Options;
using EinkTerminal.Infrastructure.Apps.Scripting;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Apps.UnitTests;

public sealed class JintDataScriptRequestTests
{
    private static readonly JsonDocument Settings = JsonDocument.Parse("{}");
    private static readonly JsonDocument Secrets = JsonDocument.Parse("{\"token\":\"secret123\"}");
    private static readonly string[] AppHosts = ["api.example.com"];

    [Test]
    [DisplayName("given a post request with an object body when run then the body is sent as json")]
    public async Task GivenAPostRequestWithAnObjectBodyWhenRunThenTheBodyIsSentAsJson()
    {
        var http = new FakeAppDataHttpClient("{\"ok\":true}");
        var runner = Runner(http);

        var result = await runner.RunAsync(
            "function data(ctx){ var r = ctx.http.request({ method: 'POST', url: 'https://api.example.com/rpc', " +
            "body: { method: 'list' } }); return { status: r.status, body: r.body }; }",
            Settings,
            Secrets,
            AppHosts,
            CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(http.SentRequests.Count).IsEqualTo(1);
        await Assert.That(http.SentRequests[0].Method).IsEqualTo(HttpMethod.Post);
        await Assert.That(http.SentRequests[0].Body).IsEqualTo("{\"method\":\"list\"}");
        await Assert.That(result.Value.RootElement.GetProperty("status").GetInt32()).IsEqualTo(200);
        await Assert.That(result.Value.RootElement.GetProperty("body").GetString()).IsEqualTo("{\"ok\":true}");
    }

    [Test]
    [DisplayName("given an error status with a header when run then the script can read both")]
    public async Task GivenAnErrorStatusWithAHeaderWhenRunThenTheScriptCanReadBoth()
    {
        var http = new FakeAppDataHttpClient("{}")
            .Responds(409, "conflict", new Dictionary<string, string> { ["x-session-id"] = "abc" });
        var runner = Runner(http);

        var result = await runner.RunAsync(
            "function data(ctx){ var r = ctx.http.request({ method: 'POST', url: 'https://api.example.com/rpc', body: '{}' }); " +
            "return { status: r.status, session: r.headers['x-session-id'] }; }",
            Settings,
            Secrets,
            AppHosts,
            CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.RootElement.GetProperty("status").GetInt32()).IsEqualTo(409);
        await Assert.That(result.Value.RootElement.GetProperty("session").GetString()).IsEqualTo("abc");
    }

    [Test]
    [DisplayName("given a session handshake when run then the retry carries the returned header")]
    public async Task GivenASessionHandshakeWhenRunThenTheRetryCarriesTheReturnedHeader()
    {
        var http = new FakeAppDataHttpClient("{}")
            .Responds(409, "", new Dictionary<string, string> { ["x-session-id"] = "abc" })
            .Responds(200, "{\"done\":true}");
        var runner = Runner(http);

        var result = await runner.RunAsync(
            "function call(ctx, id){ return ctx.http.request({ method: 'POST', url: 'https://api.example.com/rpc', " +
            "headers: id ? { 'X-Session-Id': id } : {}, body: '{}' }); } " +
            "function data(ctx){ var first = call(ctx, null); var second = call(ctx, first.headers['x-session-id']); " +
            "return JSON.parse(second.body); }",
            Settings,
            Secrets,
            AppHosts,
            CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.RootElement.GetProperty("done").GetBoolean()).IsTrue();
        await Assert.That(http.SentRequests[1].Headers["X-Session-Id"]).IsEqualTo("abc");
    }

    [Test]
    [DisplayName("given a request without a method when run then it is sent as get without body")]
    public async Task GivenARequestWithoutAMethodWhenRunThenItIsSentAsGetWithoutBody()
    {
        var http = new FakeAppDataHttpClient("{}");
        var runner = Runner(http);

        var result = await runner.RunAsync(
            "function data(ctx){ return { status: ctx.http.request({ url: 'https://api.example.com/x' }).status }; }",
            Settings,
            Secrets,
            AppHosts,
            CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(http.SentRequests[0].Method).IsEqualTo(HttpMethod.Get);
        await Assert.That(http.SentRequests[0].Body).IsNull();
    }

    [Test]
    [DisplayName("given a request to a disallowed host when run then nothing is sent")]
    public async Task GivenARequestToADisallowedHostWhenRunThenNothingIsSent()
    {
        var http = new FakeAppDataHttpClient("{}");
        var runner = Runner(http);

        var result = await runner.RunAsync(
            "function data(ctx){ return ctx.http.request({ method: 'POST', url: 'https://evil.example.org/x', body: '{}' }); }",
            Settings,
            Secrets,
            AppHosts,
            CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.data_script.host_not_allowed");
        await Assert.That(http.SentRequests.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given an unsupported method when run then nothing is sent")]
    [Arguments("DELETE")]
    [Arguments("PUT")]
    [Arguments("CONNECT")]
    public async Task GivenAnUnsupportedMethodWhenRunThenNothingIsSent(string method)
    {
        var http = new FakeAppDataHttpClient("{}");
        var runner = Runner(http);

        var result = await runner.RunAsync(
            "function data(ctx){ return ctx.http.request({ method: '" + method + "', url: 'https://api.example.com/x' }); }",
            Settings,
            Secrets,
            AppHosts,
            CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.data_script.failed");
        await Assert.That(http.SentRequests.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a body above the limit when run then nothing is sent")]
    public async Task GivenABodyAboveTheLimitWhenRunThenNothingIsSent()
    {
        var http = new FakeAppDataHttpClient("{}");
        var runner = Runner(http, new AppsOptions { DataScriptMaxRequestBodyBytes = 4 });

        var result = await runner.RunAsync(
            "function data(ctx){ return ctx.http.request({ method: 'POST', url: 'https://api.example.com/x', body: 'too long' }); }",
            Settings,
            Secrets,
            AppHosts,
            CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.data_script.failed");
        await Assert.That(http.SentRequests.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given an invalid request header when run then nothing is sent")]
    public async Task GivenAnInvalidRequestHeaderWhenRunThenNothingIsSent()
    {
        var http = new FakeAppDataHttpClient("{}");
        var runner = Runner(http);

        var result = await runner.RunAsync(
            "function data(ctx){ return ctx.http.request({ method: 'POST', url: 'https://api.example.com/x', " +
            "headers: { Authorization: 'Basic x\\r\\nInjected: evil' }, body: '{}' }); }",
            Settings,
            Secrets,
            AppHosts,
            CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.data_script.header_invalid");
        await Assert.That(http.SentRequests.Count).IsEqualTo(0);
    }

    private static JintDataScriptRunner Runner(FakeAppDataHttpClient http, AppsOptions? options = null) =>
        new(Options.Create(options ?? new AppsOptions()), http);
}
