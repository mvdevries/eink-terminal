using System.Security.Cryptography;
using System.Text;

namespace EinkTerminal.Application.Features.Rendering;

public static class ContentHash
{
    public static string Compute(string contentKey)
    {
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(contentKey));
        return Convert.ToHexStringLower(digest);
    }
}
