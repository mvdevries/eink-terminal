using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Identity.Hmac;
using EinkTerminal.Infrastructure.Identity.Options;
using EinkTerminal.Testing;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Hmac;

public sealed class HmacVerifierTests
{
    private const string Secret = "shared-secret";
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    private readonly FixedTimeProvider _clock = new(Now);
    private readonly HmacVerifier _verifier;

    public HmacVerifierTests()
    {
        _verifier = new HmacVerifier(_clock, new NonceCache(_clock), Microsoft.Extensions.Options.Options.Create(new HmacOptions { ClockSkewSeconds = 300 }));
    }

    private static SignedRequest Signed(string nonce, DateTimeOffset timestamp, string secret)
    {
        var unsigned = new SignedRequest(
            "POST",
            "/mgmt/api-tokens",
            "{\"name\":\"Claude\"}",
            timestamp.ToUnixTimeSeconds().ToString(),
            nonce,
            string.Empty);

        return unsigned with { Signature = HmacSignatureCalculator.Compute(unsigned, secret) };
    }

    [Test]
    public async Task given_a_correctly_signed_request_when_verifying_then_it_succeeds()
    {
        var result = _verifier.Verify(Signed("nonce-1", Now, Secret), Secret);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task given_a_signature_made_with_a_different_secret_when_verifying_then_it_is_rejected()
    {
        var result = _verifier.Verify(Signed("nonce-1", Now, "other-secret"), Secret);

        await Assert.That(result.Error).IsEqualTo(HmacErrors.SignatureMismatch);
    }

    [Test]
    public async Task given_a_timestamp_outside_the_window_when_verifying_then_it_is_rejected()
    {
        var result = _verifier.Verify(Signed("nonce-1", Now.AddMinutes(-10), Secret), Secret);

        await Assert.That(result.Error).IsEqualTo(HmacErrors.TimestampOutOfWindow);
    }

    [Test]
    public async Task given_a_non_numeric_timestamp_when_verifying_then_it_is_rejected()
    {
        var request = Signed("nonce-1", Now, Secret) with { Timestamp = "not-a-number" };

        var result = _verifier.Verify(request, Secret);

        await Assert.That(result.Error).IsEqualTo(HmacErrors.TimestampInvalid);
    }

    [Test]
    public async Task given_a_nonce_that_was_already_used_when_verifying_again_then_it_is_rejected()
    {
        var request = Signed("nonce-1", Now, Secret);

        var first = _verifier.Verify(request, Secret);
        var second = _verifier.Verify(request, Secret);

        await Assert.That(first.IsSuccess).IsTrue();
        await Assert.That(second.Error).IsEqualTo(HmacErrors.NonceReplayed);
    }
}
