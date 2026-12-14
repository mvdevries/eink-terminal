using EinkTerminal.Infrastructure.Identity.Hmac;
using Microsoft.AspNetCore.Http;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Hmac;

public sealed class HmacHeaderReaderTests
{
    [Test]
    [DisplayName("given hyphenated headers when reading then the values are returned")]
    public async Task GivenHyphenatedHeadersWhenReadingThenTheValuesAreReturned()
    {
        var headers = new HeaderDictionary
        {
            ["X-Eink-Key-Id"] = "ak_1",
            ["X-Eink-Timestamp"] = "1765000000",
            ["X-Eink-Nonce"] = "nonce-1",
            ["X-Eink-Signature"] = "signature",
        };

        var values = HmacHeaderReader.Read(headers);

        await Assert.That(values).IsNotNull();
        await Assert.That(values!.KeyId).IsEqualTo("ak_1");
    }

    [Test]
    [DisplayName("given underscored headers when reading then the values are returned")]
    public async Task GivenUnderscoredHeadersWhenReadingThenTheValuesAreReturned()
    {
        var headers = new HeaderDictionary
        {
            ["X_Eink_Key_Id"] = "ak_1",
            ["X_Eink_Timestamp"] = "1765000000",
            ["X_Eink_Nonce"] = "nonce-1",
            ["X_Eink_Signature"] = "signature",
        };

        var values = HmacHeaderReader.Read(headers);

        await Assert.That(values).IsNotNull();
        await Assert.That(values!.Nonce).IsEqualTo("nonce-1");
    }

    [Test]
    [DisplayName("given a missing signature header when reading then null is returned")]
    public async Task GivenAMissingSignatureHeaderWhenReadingThenNullIsReturned()
    {
        var headers = new HeaderDictionary
        {
            ["X-Eink-Key-Id"] = "ak_1",
            ["X-Eink-Timestamp"] = "1765000000",
            ["X-Eink-Nonce"] = "nonce-1",
        };

        var values = HmacHeaderReader.Read(headers);

        await Assert.That(values).IsNull();
    }
}
