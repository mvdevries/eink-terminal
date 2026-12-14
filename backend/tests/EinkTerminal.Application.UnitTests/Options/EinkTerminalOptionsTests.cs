using EinkTerminal.Application.Options;

namespace EinkTerminal.Application.UnitTests.Options;

public sealed class EinkTerminalOptionsTests
{
    [Test]
    [DisplayName("given a public base url when resolving the effective public base url then it uses the public base url")]
    public async Task GivenAPublicBaseUrlWhenResolvingTheEffectivePublicBaseUrlThenItUsesThePublicBaseUrl()
    {
        var options = new EinkTerminalOptions
        {
            BaseUrl = "http://api.internal:5080",
            PublicBaseUrl = "https://eink.example.com",
        };

        await Assert.That(options.EffectivePublicBaseUrl).IsEqualTo("https://eink.example.com");
    }

    [Test]
    [DisplayName("given an empty public base url when resolving the effective public base url then it falls back to the base url")]
    public async Task GivenAnEmptyPublicBaseUrlWhenResolvingTheEffectivePublicBaseUrlThenItFallsBackToTheBaseUrl()
    {
        var options = new EinkTerminalOptions
        {
            BaseUrl = "http://api.internal:5080",
            PublicBaseUrl = string.Empty,
        };

        await Assert.That(options.EffectivePublicBaseUrl).IsEqualTo("http://api.internal:5080");
    }

    [Test]
    [DisplayName("given a whitespace public base url when resolving the effective public base url then it falls back to the base url")]
    public async Task GivenAWhitespacePublicBaseUrlWhenResolvingTheEffectivePublicBaseUrlThenItFallsBackToTheBaseUrl()
    {
        var options = new EinkTerminalOptions
        {
            BaseUrl = "http://api.internal:5080",
            PublicBaseUrl = "   ",
        };

        await Assert.That(options.EffectivePublicBaseUrl).IsEqualTo("http://api.internal:5080");
    }
}
