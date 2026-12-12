using System.Security.Cryptography;

namespace EinkTerminal.Application.Features.Identity;

public sealed record ApiCredential(string KeyId, string Secret);

public static class ApiCredentialFactory
{
    private const string KeyIdPrefix = "ak_";

    public static ApiCredential Create()
    {
        var keyId = KeyIdPrefix + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(8));
        var secret = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        return new ApiCredential(keyId, secret);
    }
}
