using EinkTerminal.Infrastructure.Identity.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace EinkTerminal.Infrastructure.Identity.Hmac;

public static class HmacHeaderReader
{
    public static HmacHeaderValues? Read(IHeaderDictionary headers)
    {
        var keyId = Lookup(headers, HmacHeaders.KeyId);
        var timestamp = Lookup(headers, HmacHeaders.Timestamp);
        var nonce = Lookup(headers, HmacHeaders.Nonce);
        var signature = Lookup(headers, HmacHeaders.Signature);

        if (keyId is null || timestamp is null || nonce is null || signature is null)
        {
            return null;
        }

        return new HmacHeaderValues(keyId, timestamp, nonce, signature);
    }

    private static string? Lookup(IHeaderDictionary headers, string name)
    {
        if (headers.TryGetValue(name, out var value) && !StringValues.IsNullOrEmpty(value))
        {
            return value.ToString();
        }

        var underscored = name.Replace('-', '_');
        if (headers.TryGetValue(underscored, out var alternate) && !StringValues.IsNullOrEmpty(alternate))
        {
            return alternate.ToString();
        }

        return null;
    }
}
