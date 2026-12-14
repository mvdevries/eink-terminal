using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Identity.Hmac;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Hmac;

public sealed class HmacSignatureCalculatorTests
{
    private static SignedRequest SampleRequest() =>
        new("POST", "/mgmt/api-tokens", "{\"name\":\"Claude\"}", "1765000000", "nonce-1", string.Empty);

    [Test]
    [DisplayName("given the same request and secret when computing twice then the signatures match")]
    public async Task GivenTheSameRequestAndSecretWhenComputingTwiceThenTheSignaturesMatch()
    {
        var first = HmacSignatureCalculator.Compute(SampleRequest(), "shared-secret");
        var second = HmacSignatureCalculator.Compute(SampleRequest(), "shared-secret");

        await Assert.That(first).IsEqualTo(second);
    }

    [Test]
    [DisplayName("given the same request when computing with a different secret then the signatures differ")]
    public async Task GivenTheSameRequestWhenComputingWithADifferentSecretThenTheSignaturesDiffer()
    {
        var first = HmacSignatureCalculator.Compute(SampleRequest(), "shared-secret");
        var second = HmacSignatureCalculator.Compute(SampleRequest(), "other-secret");

        await Assert.That(first).IsNotEqualTo(second);
    }
}
