using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Identity.Security;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Security;

public sealed class AccessTokenDeviceRequestVerifierTests
{
    private readonly AccessTokenDeviceRequestVerifier _verifier = new();

    [Test]
    [DisplayName("given a proof without a signature when verifying then it succeeds")]
    public async Task GivenAProofWithoutASignatureWhenVerifyingThenItSucceeds()
    {
        var proof = Proof(timestamp: null, nonce: null, signature: null);

        var result = await _verifier.VerifyAsync(proof, "secret", CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given a proof with a signature when verifying then it is accepted")]
    public async Task GivenAProofWithASignatureWhenVerifyingThenItIsAccepted()
    {
        var proof = Proof(timestamp: "1700000000", nonce: "nonce-123", signature: "ignored-signature");

        var result = await _verifier.VerifyAsync(proof, "secret", CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    private static DeviceRequestProof Proof(string? timestamp, string? nonce, string? signature) =>
        new("GET", "/api/display", ReadOnlyMemory<byte>.Empty, timestamp, nonce, signature);
}
