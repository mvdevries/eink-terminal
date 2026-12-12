using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Identity.Security;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Security;

public sealed class AccessTokenDeviceRequestVerifierTests
{
    private readonly AccessTokenDeviceRequestVerifier _verifier = new();

    [Test]
    public async Task given_a_proof_without_a_signature_when_verifying_then_it_succeeds()
    {
        var proof = Proof(timestamp: null, nonce: null, signature: null);

        var result = await _verifier.VerifyAsync(proof, "secret", CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task given_a_proof_with_a_signature_when_verifying_then_it_is_accepted()
    {
        var proof = Proof(timestamp: "1700000000", nonce: "nonce-123", signature: "ignored-signature");

        var result = await _verifier.VerifyAsync(proof, "secret", CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    private static DeviceRequestProof Proof(string? timestamp, string? nonce, string? signature) =>
        new("GET", "/api/display", ReadOnlyMemory<byte>.Empty, timestamp, nonce, signature);
}
