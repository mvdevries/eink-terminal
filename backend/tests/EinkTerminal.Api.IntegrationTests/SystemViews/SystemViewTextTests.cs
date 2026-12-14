using EinkTerminal.Api.Endpoints.Internal;

namespace EinkTerminal.Api.IntegrationTests.SystemViews;

public sealed class SystemViewTextTests
{
    [Test]
    [DisplayName("given short text when wrapping then one line is returned")]
    public async Task GivenShortTextWhenWrappingThenOneLineIsReturned()
    {
        var lines = SystemViewText.Wrap("hello world", 34, 2);

        await Assert.That(lines.Count).IsEqualTo(1);
        await Assert.That(lines[0]).IsEqualTo("hello world");
    }

    [Test]
    [DisplayName("given text longer than the width when wrapping then it breaks at a space")]
    public async Task GivenTextLongerThanTheWidthWhenWrappingThenItBreaksAtASpace()
    {
        var lines = SystemViewText.Wrap("aaaa bbbb cccc", 9, 3);

        await Assert.That(lines.Count).IsEqualTo(2);
        await Assert.That(lines[0]).IsEqualTo("aaaa bbbb");
        await Assert.That(lines[1]).IsEqualTo("cccc");
    }

    [Test]
    [DisplayName("given more lines than allowed when wrapping then the last line ends with an ellipsis")]
    public async Task GivenMoreLinesThanAllowedWhenWrappingThenTheLastLineEndsWithAnEllipsis()
    {
        var lines = SystemViewText.Wrap("aaaa bbbb cccc dddd", 8, 2);

        await Assert.That(lines.Count).IsEqualTo(2);
        await Assert.That(lines[1]).IsEqualTo("bbbb…");
    }

    [Test]
    [DisplayName("given a word longer than the width when wrapping then it is split without an empty first line")]
    public async Task GivenAWordLongerThanTheWidthWhenWrappingThenItIsSplitWithoutAnEmptyFirstLine()
    {
        var lines = SystemViewText.Wrap(new string('x', 20), 10, 3);

        await Assert.That(lines.Count).IsEqualTo(2);
        await Assert.That(lines[0].Length).IsEqualTo(10);
    }

    [Test]
    [DisplayName("given blank text when wrapping then no lines are returned")]
    public async Task GivenBlankTextWhenWrappingThenNoLinesAreReturned()
    {
        var lines = SystemViewText.Wrap("   ", 34, 2);

        await Assert.That(lines.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given text with line breaks when wrapping then whitespace is normalised")]
    public async Task GivenTextWithLineBreaksWhenWrappingThenWhitespaceIsNormalised()
    {
        var lines = SystemViewText.Wrap("a\nb\tc", 34, 2);

        await Assert.That(lines[0]).IsEqualTo("a b c");
    }
}
