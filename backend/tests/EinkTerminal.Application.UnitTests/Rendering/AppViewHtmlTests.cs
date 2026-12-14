using System.Text.Json;
using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class AppViewHtmlTests
{
    [Test]
    [DisplayName("given a document with a head when injecting then it exposes window settings and data")]
    public async Task GivenADocumentWithAHeadWhenInjectingThenItExposesWindowSettingsAndData()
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
    [DisplayName("given an app script when injecting then the payload runs before it")]
    public async Task GivenAnAppScriptWhenInjectingThenThePayloadRunsBeforeIt()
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
    [DisplayName("given a header element before the head when injecting then it targets the head")]
    public async Task GivenAHeaderElementBeforeTheHeadWhenInjectingThenItTargetsTheHead()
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
    [DisplayName("given data with a closing script tag when injecting then it cannot break out of the script")]
    public async Task GivenDataWithAClosingScriptTagWhenInjectingThenItCannotBreakOutOfTheScript()
    {
        var document = "<html><head></head><body></body></html>";
        var payload = "{\"settings\":{},\"data\":{\"html\":\"</script><script>alert(1)</script>\"}}";

        var html = AppViewHtml.Inject(document, payload);

        await Assert.That(html.Contains("</script><script>alert", StringComparison.Ordinal)).IsFalse();
        await Assert.That(html.Contains("\\u003c/script\\u003e", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a document without a head or html when injecting then the payload is prepended")]
    public async Task GivenADocumentWithoutAHeadOrHtmlWhenInjectingThenThePayloadIsPrepended()
    {
        var document = "<div>fragment</div>";
        var payload = "{\"settings\":{},\"data\":{}}";

        var html = AppViewHtml.Inject(document, payload);

        await Assert.That(html.StartsWith("<script>", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.EndsWith("<div>fragment</div>", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a next slide name with markup when injecting then it cannot close the script")]
    public async Task GivenANextSlideNameWithMarkupWhenInjectingThenItCannotCloseTheScript()
    {
        using var settings = JsonDocument.Parse("{}");
        using var data = JsonDocument.Parse("{}");
        var state = DeviceScreenStateTests.Sample with { NextSlideName = "</script><script>alert(1)</script>" };

        var html = AppViewHtml.Inject("<html><head></head><body></body></html>", SlideSettingsPayload.Build(settings, data, state));

        await Assert.That(html).DoesNotContain("</script><script>alert(1)");
        await Assert.That(html).Contains("window.deviceState=payload.deviceState");
    }
}
