using EinkTerminal.Api.Endpoints.Internal;

namespace EinkTerminal.Api.IntegrationTests.SystemViews;

public sealed class SystemViewRendererTests
{
    [Test]
    public async Task Given_an_idle_message_when_rendering_then_the_message_is_shown()
    {
        var html = SystemViewRenderer.Idle("Nothing scheduled today");

        await Assert.That(html.StartsWith("<!DOCTYPE html>", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("Nothing scheduled today", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    public async Task Given_an_idle_message_when_rendering_then_no_eyebrow_label_is_shown()
    {
        var html = SystemViewRenderer.Idle("Nothing scheduled today");

        await Assert.That(html.Contains("class=\"eyebrow\"", StringComparison.Ordinal)).IsFalse();
    }

    [Test]
    public async Task Given_html_in_the_idle_message_when_rendering_then_it_is_escaped()
    {
        var html = SystemViewRenderer.Idle("<script>alert(1)</script>");

        await Assert.That(html.Contains("<script>", StringComparison.Ordinal)).IsFalse();
        await Assert.That(html.Contains("&lt;script&gt;", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    public async Task Given_a_management_url_when_rendering_pending_then_it_is_shown()
    {
        var html = SystemViewRenderer.Pending("http://eink.test");

        await Assert.That(html.Contains("Waiting for approval", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("http://eink.test", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    public async Task Given_a_reason_when_rendering_error_then_the_reason_is_shown()
    {
        var html = SystemViewRenderer.Error("timeout");

        await Assert.That(html.Contains("Render failed", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("timeout", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    public async Task Given_no_reason_when_rendering_error_then_no_detail_is_shown()
    {
        var html = SystemViewRenderer.Error(null);

        await Assert.That(html.Contains("Render failed", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("class=\"detail\"", StringComparison.Ordinal)).IsFalse();
    }
}
