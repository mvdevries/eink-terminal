using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class AppViewHtmlTests
{
    [Test]
    public async Task Given_a_document_with_a_head_when_injecting_then_it_exposes_window_settings_and_data()
    {
        var document = "<!DOCTYPE html><html><head><title>x</title></head><body><script src=\"app.js\"></script></body></html>";
        var payload = "{\"settings\":{\"location\":\"Amsterdam\"},\"data\":{\"temp\":21}}";

        var html = AppViewHtml.Inject(document, payload);

        await Assert.That(html.Contains("window.settings=payload.settings", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("window.data=payload.data", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("\"location\":\"Amsterdam\"", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("\"temp\":21", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    public async Task Given_an_app_script_when_injecting_then_the_payload_runs_before_it()
    {
        var document = "<html><head></head><body><script src=\"app.js\"></script></body></html>";
        var payload = "{\"settings\":{},\"data\":{}}";

        var html = AppViewHtml.Inject(document, payload);

        var payloadIndex = html.IndexOf("window.data", StringComparison.Ordinal);
        var appScriptIndex = html.IndexOf("app.js", StringComparison.Ordinal);
        var headCloseIndex = html.IndexOf("</head>", StringComparison.Ordinal);

        await Assert.That(payloadIndex < appScriptIndex).IsTrue();
        await Assert.That(payloadIndex < headCloseIndex).IsTrue();
    }

    [Test]
    public async Task Given_a_header_element_before_the_head_when_injecting_then_it_targets_the_head()
    {
        var document = "<html><header>nav</header><head></head><body></body></html>";
        var payload = "{\"settings\":{},\"data\":{}}";

        var html = AppViewHtml.Inject(document, payload);

        var payloadIndex = html.IndexOf("window.data", StringComparison.Ordinal);
        var headOpenIndex = html.IndexOf("<head>", StringComparison.Ordinal);
        var headCloseIndex = html.IndexOf("</head>", StringComparison.Ordinal);

        await Assert.That(payloadIndex > headOpenIndex).IsTrue();
        await Assert.That(payloadIndex < headCloseIndex).IsTrue();
    }

    [Test]
    public async Task Given_data_with_a_closing_script_tag_when_injecting_then_it_cannot_break_out_of_the_script()
    {
        var document = "<html><head></head><body></body></html>";
        var payload = "{\"settings\":{},\"data\":{\"html\":\"</script><script>alert(1)</script>\"}}";

        var html = AppViewHtml.Inject(document, payload);

        await Assert.That(html.Contains("</script><script>alert", StringComparison.Ordinal)).IsFalse();
        await Assert.That(html.Contains("\\u003c/script\\u003e", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    public async Task Given_a_document_without_a_head_or_html_when_injecting_then_the_payload_is_prepended()
    {
        var document = "<div>fragment</div>";
        var payload = "{\"settings\":{},\"data\":{}}";

        var html = AppViewHtml.Inject(document, payload);

        await Assert.That(html.StartsWith("<script>", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.EndsWith("<div>fragment</div>", StringComparison.Ordinal)).IsTrue();
    }
}
