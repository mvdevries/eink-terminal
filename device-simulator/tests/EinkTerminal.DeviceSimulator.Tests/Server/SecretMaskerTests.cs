using EinkTerminal.DeviceSimulator.Server;

namespace EinkTerminal.DeviceSimulator.Tests.Server;

public sealed class SecretMaskerTests
{
    [Test]
    [DisplayName("given a token when masking then only the last four characters are visible")]
    public async Task GivenATokenWhenMaskingThenOnlyTheLastFourCharactersAreVisible()
    {
        var masked = SecretMasker.MaskToken("test-api-key-0001");

        await Assert.That(masked).IsEqualTo("••••0001");
    }

    [Test]
    [DisplayName("given access token header when masking headers then the token is masked")]
    public async Task GivenAccessTokenHeaderWhenMaskingHeadersThenTheTokenIsMasked()
    {
        KeyValuePair<string, string>[] headers = [new("ID", "AA:BB:CC:00:11:22"), new("Access-Token", "test-api-key-0001")];

        var masked = SecretMasker.MaskHeaders(headers);

        await Assert.That(masked[0].Value).IsEqualTo("AA:BB:CC:00:11:22");
        await Assert.That(masked[1].Value).IsEqualTo("••••0001");
    }

    [Test]
    [DisplayName("given a setup body when masking then the api key is masked")]
    public async Task GivenASetupBodyWhenMaskingThenTheApiKeyIsMasked()
    {
        const string body = """{"api_key":"test-api-key-0001","friendly_id":"ABC123"}""";

        var masked = SecretMasker.MaskJsonBody(body);

        await Assert.That(masked.Contains("test-api-key-0001", StringComparison.Ordinal)).IsFalse();
        await Assert.That(masked.Contains("••••0001", StringComparison.Ordinal)).IsTrue();
        await Assert.That(masked.Contains("ABC123", StringComparison.Ordinal)).IsTrue();
    }
}
