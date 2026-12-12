using EinkTerminal.Domain.Common;

namespace EinkTerminal.Infrastructure.Identity.Hmac;

public static class HmacErrors
{
    public static readonly Error TimestampInvalid =
        Error.Invalid("auth.hmac.timestamp_invalid", "The request timestamp is not a valid unix timestamp.");

    public static readonly Error TimestampOutOfWindow =
        Error.Invalid("auth.hmac.timestamp_out_of_window", "The request timestamp is outside the accepted window.");

    public static readonly Error SignatureMismatch =
        Error.Invalid("auth.hmac.signature_mismatch", "The request signature is invalid.");

    public static readonly Error NonceReplayed =
        Error.Invalid("auth.hmac.nonce_replayed", "The request nonce has already been used.");
}
