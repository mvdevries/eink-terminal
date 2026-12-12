namespace EinkTerminal.Infrastructure.Identity.Hmac;

public sealed record HmacHeaderValues(string KeyId, string Timestamp, string Nonce, string Signature);
