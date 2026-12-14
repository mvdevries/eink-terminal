using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class DeviceCredentialsTests
{
    [Test]
    [DisplayName("given a generated friendly id when inspected then it is six readable characters")]
    public async Task GivenAGeneratedFriendlyIdWhenInspectedThenItIsSixReadableCharacters()
    {
        var friendlyId = DeviceCredentials.NewFriendlyId();

        await Assert.That(friendlyId.Length).IsEqualTo(6);
        await Assert.That(friendlyId.All(character => char.IsAsciiLetterUpper(character) || char.IsAsciiDigit(character))).IsTrue();
        await Assert.That(friendlyId.IndexOfAny(['0', 'O', '1', 'I'])).IsEqualTo(-1);
    }

    [Test]
    [DisplayName("given two generated access tokens when compared then they differ")]
    public async Task GivenTwoGeneratedAccessTokensWhenComparedThenTheyDiffer()
    {
        var first = DeviceCredentials.NewAccessToken();
        var second = DeviceCredentials.NewAccessToken();

        await Assert.That(first).IsNotEqualTo(second);
        await Assert.That(first.Length).IsEqualTo(48);
    }

    [Test]
    [DisplayName("given the same token when compared then it matches")]
    public async Task GivenTheSameTokenWhenComparedThenItMatches()
    {
        await Assert.That(DeviceCredentials.TokensMatch("secret", "secret")).IsTrue();
    }

    [Test]
    [DisplayName("given a different or missing token when compared then it does not match")]
    [Arguments("secret", "Secret")]
    [Arguments("secret", "secret ")]
    [Arguments("secret", "")]
    [Arguments("secret", null)]
    public async Task GivenADifferentOrMissingTokenWhenComparedThenItDoesNotMatch(string expected, string? presented)
    {
        await Assert.That(DeviceCredentials.TokensMatch(expected, presented)).IsFalse();
    }
}
