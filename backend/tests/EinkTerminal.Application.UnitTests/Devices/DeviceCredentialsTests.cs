using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class DeviceCredentialsTests
{
    [Test]
    public async Task Given_a_generated_friendly_id_when_inspected_then_it_is_six_readable_characters()
    {
        var friendlyId = DeviceCredentials.NewFriendlyId();

        await Assert.That(friendlyId.Length).IsEqualTo(6);
        await Assert.That(friendlyId.All(character => char.IsAsciiLetterUpper(character) || char.IsAsciiDigit(character))).IsTrue();
        await Assert.That(friendlyId.IndexOfAny(['0', 'O', '1', 'I'])).IsEqualTo(-1);
    }

    [Test]
    public async Task Given_two_generated_access_tokens_when_compared_then_they_differ()
    {
        var first = DeviceCredentials.NewAccessToken();
        var second = DeviceCredentials.NewAccessToken();

        await Assert.That(first).IsNotEqualTo(second);
        await Assert.That(first.Length).IsEqualTo(48);
    }

    [Test]
    public async Task Given_the_same_token_when_compared_then_it_matches()
    {
        await Assert.That(DeviceCredentials.TokensMatch("secret", "secret")).IsTrue();
    }

    [Test]
    [Arguments("secret", "Secret")]
    [Arguments("secret", "secret ")]
    [Arguments("secret", "")]
    [Arguments("secret", null)]
    public async Task Given_a_different_or_missing_token_when_compared_then_it_does_not_match(string expected, string? presented)
    {
        await Assert.That(DeviceCredentials.TokensMatch(expected, presented)).IsFalse();
    }
}
