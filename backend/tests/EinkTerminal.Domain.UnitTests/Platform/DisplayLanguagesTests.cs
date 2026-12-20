using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Domain.UnitTests.Platform;

public sealed class DisplayLanguagesTests
{
    [Test]
    [DisplayName("given a supported language when checking then it is supported")]
    [Arguments("en")]
    [Arguments("nl")]
    public async Task GivenASupportedLanguageWhenCheckingThenItIsSupported(string language)
    {
        var supported = DisplayLanguages.IsSupported(language);

        await Assert.That(supported).IsTrue();
    }

    [Test]
    [DisplayName("given an unknown or empty language when falling back then english is used")]
    [Arguments("de")]
    [Arguments("NL")]
    [Arguments(null)]
    public async Task GivenAnUnknownOrEmptyLanguageWhenFallingBackThenEnglishIsUsed(string? language)
    {
        var result = DisplayLanguages.OrDefault(language);

        await Assert.That(result).IsEqualTo(DisplayLanguages.English);
    }
}
