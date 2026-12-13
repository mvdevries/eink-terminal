using EinkTerminal.DeviceSimulator.Server;

namespace EinkTerminal.DeviceSimulator.Tests.Server;

public sealed class SecretMaskerTests
{
    [Test]
    public async Task given_a_token_when_masking_then_only_the_last_four_characters_are_visible()
    {
        var masked = SecretMasker.MaskToken("test-api-key-0001");

        await Assert.That(masked).IsEqualTo("••••0001");
    }

    [Test]
    public async Task given_access_token_header_when_masking_headers_then_the_token_is_masked()
    {
        KeyValuePair<string, string>[] headers = [new("ID", "AA:BB:CC:00:11:22"), new("Access-Token", "test-api-key-0001")];

        var masked = SecretMasker.MaskHeaders(headers);

        await Assert.That(masked[0].Value).IsEqualTo("AA:BB:CC:00:11:22");
        await Assert.That(masked[1].Value).IsEqualTo("••••0001");
    }

    [Test]
    public async Task given_a_setup_body_when_masking_then_the_api_key_is_masked()
    {
        const string body = """{"api_key":"test-api-key-0001","friendly_id":"ABC123"}""";

        var masked = SecretMasker.MaskJsonBody(body);

        await Assert.That(masked.Contains("test-api-key-0001", StringComparison.Ordinal)).IsFalse();
        await Assert.That(masked.Contains("••••0001", StringComparison.Ordinal)).IsTrue();
        await Assert.That(masked.Contains("ABC123", StringComparison.Ordinal)).IsTrue();
    }
}
