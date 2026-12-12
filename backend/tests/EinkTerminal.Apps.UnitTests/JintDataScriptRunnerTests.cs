using System.Text.Json;
using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Infrastructure.Apps.Options;
using EinkTerminal.Infrastructure.Apps.Scripting;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Apps.UnitTests;

public sealed class JintDataScriptRunnerTests
{
    private static readonly JsonDocument Settings = JsonDocument.Parse("{\"location\":\"Amsterdam\"}");
    private static readonly Dictionary<string, string> Secrets = new() { ["apiKey"] = "secret123" };

    [Test]
    public async Task given_a_script_that_returns_data_when_run_then_the_object_is_returned()
    {
        var runner = Runner(new AppsOptions());

        var result = await runner.RunAsync(
            "function data(ctx){ return { city: ctx.settings.location, key: ctx.secrets.apiKey }; }",
            Settings,
            Secrets,
            CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.RootElement.GetProperty("city").GetString()).IsEqualTo("Amsterdam");
        await Assert.That(result.Value.RootElement.GetProperty("key").GetString()).IsEqualTo("secret123");
    }

    [Test]
    public async Task given_a_script_without_a_data_function_when_run_then_it_reports_no_entry()
    {
        var runner = Runner(new AppsOptions());

        var result = await runner.RunAsync("var x = 1;", Settings, Secrets, CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.data_script.no_entry");
    }

    [Test]
    public async Task given_a_script_that_touches_the_clr_when_run_then_it_fails()
    {
        var runner = Runner(new AppsOptions());

        var result = await runner.RunAsync(
            "function data(){ return System.Environment.MachineName; }",
            Settings,
            Secrets,
            CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.data_script.failed");
    }

    [Test]
    public async Task given_a_script_that_never_ends_when_run_then_it_is_stopped()
    {
        var runner = Runner(new AppsOptions { DataScriptMaxStatements = 2000 });

        var result = await runner.RunAsync(
            "function data(){ while(true){} }",
            Settings,
            Secrets,
            CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.data_script.timed_out");
    }

    [Test]
    public async Task given_a_script_that_returns_too_much_when_run_then_it_is_rejected()
    {
        var runner = Runner(new AppsOptions { DataScriptMaxOutputBytes = 8 });

        var result = await runner.RunAsync(
            "function data(){ return { big: 'aaaaaaaaaaaaaaaaaaaaaaaaaaaa' }; }",
            Settings,
            Secrets,
            CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.data_script.output_too_large");
    }

    [Test]
    public async Task given_a_fetch_to_a_disallowed_host_when_run_then_it_is_blocked()
    {
        var options = new AppsOptions { AllowedDataHosts = ["api.example.com"] };
        var http = new FakeAppDataHttpClient("{\"ok\":true}");
        var runner = new JintDataScriptRunner(Options.Create(options), http);

        var result = await runner.RunAsync(
            "function data(ctx){ return { v: ctx.http.getText('https://evil.example.org/x') }; }",
            Settings,
            Secrets,
            CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.data_script.host_not_allowed");
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }

    [Test]
    public async Task given_a_fetch_to_an_allowed_host_when_run_then_the_data_is_used()
    {
        var options = new AppsOptions { AllowedDataHosts = ["api.example.com"] };
        var http = new FakeAppDataHttpClient("{\"ok\":true}");
        var runner = new JintDataScriptRunner(Options.Create(options), http);

        var result = await runner.RunAsync(
            "function data(ctx){ return ctx.http.getJson('https://api.example.com/x'); }",
            Settings,
            Secrets,
            CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.RootElement.GetProperty("ok").GetBoolean()).IsTrue();
        await Assert.That(http.Requests.Count).IsEqualTo(1);
    }

    private static JintDataScriptRunner Runner(AppsOptions options) =>
        new(Options.Create(options), new FakeAppDataHttpClient("{}"));
}
