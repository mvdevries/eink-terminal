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
    [DisplayName("given a correctly signed request when verifying then it succeeds")]
    public async Task GivenACorrectlySignedRequestWhenVerifyingThenItSucceeds()
    {
        var result = _verifier.Verify(Signed("nonce-1", Now, Secret), Secret);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given a signature made with a different secret when verifying then it is rejected")]
    public async Task GivenASignatureMadeWithADifferentSecretWhenVerifyingThenItIsRejected()
    {
        var result = _verifier.Verify(Signed("nonce-1", Now, "other-secret"), Secret);

        await Assert.That(result.Error).IsEqualTo(HmacErrors.SignatureMismatch);
    }

    [Test]
    [DisplayName("given a timestamp outside the window when verifying then it is rejected")]
    public async Task GivenATimestampOutsideTheWindowWhenVerifyingThenItIsRejected()
    {
        var result = _verifier.Verify(Signed("nonce-1", Now.AddMinutes(-10), Secret), Secret);

        await Assert.That(result.Error).IsEqualTo(HmacErrors.TimestampOutOfWindow);
    }

    [Test]
    [DisplayName("given a non numeric timestamp when verifying then it is rejected")]
    public async Task GivenANonNumericTimestampWhenVerifyingThenItIsRejected()
    {
        var request = Signed("nonce-1", Now, Secret) with { Timestamp = "not-a-number" };

        var result = _verifier.Verify(request, Secret);

        await Assert.That(result.Error).IsEqualTo(HmacErrors.TimestampInvalid);
    }

    [Test]
    [DisplayName("given a nonce that was already used when verifying again then it is rejected")]
    public async Task GivenANonceThatWasAlreadyUsedWhenVerifyingAgainThenItIsRejected()
    {
        var request = Signed("nonce-1", Now, Secret);

        var first = _verifier.Verify(request, Secret);
        var second = _verifier.Verify(request, Secret);

        await Assert.That(first.IsSuccess).IsTrue();
        await Assert.That(second.Error).IsEqualTo(HmacErrors.NonceReplayed);
    }
}
