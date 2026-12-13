using EinkTerminal.Application.Options;

namespace EinkTerminal.Application.UnitTests.Options;

public sealed class EinkTerminalOptionsTests
{
    [Test]
    public async Task given_a_public_base_url_when_resolving_the_effective_public_base_url_then_it_uses_the_public_base_url()
    {
        var options = new EinkTerminalOptions
        {
            BaseUrl = "http://api.internal:5080",
            PublicBaseUrl = "https://eink.example.com",
        };

        await Assert.That(options.EffectivePublicBaseUrl).IsEqualTo("https://eink.example.com");
    }

    [Test]
    public async Task given_an_empty_public_base_url_when_resolving_the_effective_public_base_url_then_it_falls_back_to_the_base_url()
    {
        var options = new EinkTerminalOptions
        {
            BaseUrl = "http://api.internal:5080",
            PublicBaseUrl = string.Empty,
        };

        await Assert.That(options.EffectivePublicBaseUrl).IsEqualTo("http://api.internal:5080");
    }

    [Test]
    public async Task given_a_whitespace_public_base_url_when_resolving_the_effective_public_base_url_then_it_falls_back_to_the_base_url()
    {
        var options = new EinkTerminalOptions
        {
            BaseUrl = "http://api.internal:5080",
            PublicBaseUrl = "   ",
        };

        await Assert.That(options.EffectivePublicBaseUrl).IsEqualTo("http://api.internal:5080");
    }
}
