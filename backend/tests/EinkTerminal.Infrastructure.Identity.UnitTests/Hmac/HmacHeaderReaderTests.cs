using EinkTerminal.Infrastructure.Identity.Hmac;
using Microsoft.AspNetCore.Http;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Hmac;

public sealed class HmacHeaderReaderTests
{
    [Test]
    public async Task given_hyphenated_headers_when_reading_then_the_values_are_returned()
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
    public async Task given_underscored_headers_when_reading_then_the_values_are_returned()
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
    public async Task given_a_missing_signature_header_when_reading_then_null_is_returned()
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
