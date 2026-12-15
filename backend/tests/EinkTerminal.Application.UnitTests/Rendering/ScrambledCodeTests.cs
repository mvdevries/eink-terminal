using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class ScrambledCodeTests
{
    [Test]
    [DisplayName("given every number that fits a width when encoding then each gets its own code")]
    public async Task GivenEveryNumberThatFitsAWidthWhenEncodingThenEachGetsItsOwnCode()
    {
        var capacity = ScrambledCode.Capacity(3);

        var codes = Enumerable.Range(0, (int)capacity).Select(number => ScrambledCode.Encode(number, 3)).ToHashSet();

        await Assert.That(codes.Count).IsEqualTo((int)capacity);
    }

    [Test]
    [DisplayName("given a number when encoding then the code has exactly the requested width in lowercase base36")]
    [Arguments(1L, 4)]
    [Arguments(1_679_615L, 4)]
    [Arguments(7L, 5)]
    public async Task GivenANumberWhenEncodingThenTheCodeHasExactlyTheRequestedWidthInLowercaseBase36(long number, int width)
    {
        var code = ScrambledCode.Encode(number, width);

        await Assert.That(code.Length).IsEqualTo(width);
        await Assert.That(code.All(character => char.IsAsciiDigit(character) || char.IsAsciiLetterLower(character))).IsTrue();
    }

    [Test]
    [DisplayName("given consecutive numbers when encoding then the codes do not read as a counter")]
    public async Task GivenConsecutiveNumbersWhenEncodingThenTheCodesDoNotReadAsACounter()
    {
        var first = ScrambledCode.Encode(7, 5);
        var second = ScrambledCode.Encode(8, 5);

        await Assert.That(first).IsNotEqualTo("00007");
        await Assert.That(second[..3]).IsNotEqualTo(first[..3]);
    }

    [Test]
    [DisplayName("given a number beyond the width when encoding then it is refused")]
    public async Task GivenANumberBeyondTheWidthWhenEncodingThenItIsRefused()
    {
        var encode = () => ScrambledCode.Encode(ScrambledCode.Capacity(2), 2);

        await Assert.That(encode).Throws<ArgumentOutOfRangeException>();
    }
}
