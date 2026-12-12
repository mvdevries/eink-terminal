using System.Security.Cryptography;
using System.Text;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Identity.Options;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Identity.Hmac;

public sealed class HmacVerifier(TimeProvider timeProvider, NonceCache nonceCache, IOptions<HmacOptions> options) : IHmacVerifier
{
    public Result Verify(SignedRequest request, string secret)
    {
        if (!long.TryParse(request.Timestamp, out var unixSeconds))
        {
            return HmacErrors.TimestampInvalid;
        }

        var now = timeProvider.GetUtcNow();
        var skew = TimeSpan.FromSeconds(options.Value.ClockSkewSeconds);
        var timestamp = DateTimeOffset.FromUnixTimeSeconds(unixSeconds);
        if (timestamp < now - skew || timestamp > now + skew)
        {
            return HmacErrors.TimestampOutOfWindow;
        }

        var expected = HmacSignatureCalculator.Compute(request, secret);
        if (!AreEqual(expected, request.Signature))
        {
            return HmacErrors.SignatureMismatch;
        }

        if (!nonceCache.TryRegister(request.Nonce, now + skew))
        {
            return HmacErrors.NonceReplayed;
        }

        return Result.Success();
    }

    private static bool AreEqual(string expected, string provided) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected),
            Encoding.UTF8.GetBytes(provided ?? string.Empty));
}
