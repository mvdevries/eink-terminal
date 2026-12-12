using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Identity.Hmac;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Hmac;

public sealed class HmacSignatureCalculatorTests
{
    private static SignedRequest SampleRequest() =>
        new("POST", "/mgmt/api-tokens", "{\"name\":\"Claude\"}", "1765000000", "nonce-1", string.Empty);

    [Test]
    public async Task given_the_same_request_and_secret_when_computing_twice_then_the_signatures_match()
    {
        var first = HmacSignatureCalculator.Compute(SampleRequest(), "shared-secret");
        var second = HmacSignatureCalculator.Compute(SampleRequest(), "shared-secret");

        await Assert.That(first).IsEqualTo(second);
    }

    [Test]
    public async Task given_the_same_request_when_computing_with_a_different_secret_then_the_signatures_differ()
    {
        var first = HmacSignatureCalculator.Compute(SampleRequest(), "shared-secret");
        var second = HmacSignatureCalculator.Compute(SampleRequest(), "other-secret");

        await Assert.That(first).IsNotEqualTo(second);
    }
}
