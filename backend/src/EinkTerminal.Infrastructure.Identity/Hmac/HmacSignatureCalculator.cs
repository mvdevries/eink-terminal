using System.Security.Cryptography;
using System.Text;
using EinkTerminal.Application.Ports;

namespace EinkTerminal.Infrastructure.Identity.Hmac;

public static class HmacSignatureCalculator
{
    public static string Compute(SignedRequest request, string secret)
    {
        var bodyHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(request.Body ?? string.Empty)));
        var canonical = string.Join(
            '\n',
            (request.Method ?? string.Empty).ToUpperInvariant(),
            request.Path ?? string.Empty,
            request.Timestamp ?? string.Empty,
            request.Nonce ?? string.Empty,
            bodyHash);

        var signature = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(canonical));
        return Convert.ToBase64String(signature);
    }
}
