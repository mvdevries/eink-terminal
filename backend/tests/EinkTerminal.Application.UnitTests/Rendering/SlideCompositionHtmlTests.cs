using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SlideCompositionHtmlTests
{
    [Test]
    [DisplayName("given a full slide when building then it renders one full width pane")]
    public async Task GivenAFullSlideWhenBuildingThenItRendersOneFullWidthPane()
    {
        var model = new CompositionModel(Layout.Full, [
            new CompositionView(ViewPosition.Full, new Uri("http://localhost/internal/apps/weather/index.html"), "{}"),
        ]);

        var html = SlideCompositionHtml.Build(model);

        await Assert.That(CountOccurrences(html, "<iframe")).IsEqualTo(1);
        await Assert.That(html.Contains("width=\"800\"", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a split slide when building then it renders two half width panes left before right")]
    public async Task GivenASplitSlideWhenBuildingThenItRendersTwoHalfWidthPanesLeftBeforeRight()
    {
        var model = new CompositionModel(Layout.Split, [
            new CompositionView(ViewPosition.Right, new Uri("http://localhost/right"), "{}"),
            new CompositionView(ViewPosition.Left, new Uri("http://localhost/left"), "{}"),
        ]);

        var html = SlideCompositionHtml.Build(model);

        await Assert.That(CountOccurrences(html, "<iframe")).IsEqualTo(2);
        await Assert.That(html.Contains("width=\"400\"", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.IndexOf("http://localhost/left", StringComparison.Ordinal) < html.IndexOf("http://localhost/right", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given settings with markup when building then it escapes the script payload")]
    public async Task GivenSettingsWithMarkupWhenBuildingThenItEscapesTheScriptPayload()
    {
        var model = new CompositionModel(Layout.Full, [
            new CompositionView(ViewPosition.Full, new Uri("http://localhost/view"), "{\"html\":\"</script>\"}"),
        ]);

        var html = SlideCompositionHtml.Build(model);

        await Assert.That(html.Contains("</script>\"}", StringComparison.Ordinal)).IsFalse();
        await Assert.That(html.Contains("\\u003c/script\\u003e", StringComparison.Ordinal)).IsTrue();
    }

    private static int CountOccurrences(string value, string token)
    {
        var count = 0;
        var index = 0;
        while ((index = value.IndexOf(token, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += token.Length;
        }

        return count;
    }
}
