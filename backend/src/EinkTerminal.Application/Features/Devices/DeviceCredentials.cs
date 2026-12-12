using System.Security.Cryptography;
using System.Text;

namespace EinkTerminal.Application.Features.Devices;

public static class DeviceCredentials
{
    private const string FriendlyIdAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int FriendlyIdLength = 6;
    private const int AccessTokenBytes = 24;

    public static string NewFriendlyId() =>
        new(RandomNumberGenerator.GetItems<char>(FriendlyIdAlphabet, FriendlyIdLength));

    public static string NewAccessToken() =>
        Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(AccessTokenBytes));

    public static bool TokensMatch(string expected, string? presented)
    {
        if (string.IsNullOrEmpty(presented))
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected),
            Encoding.UTF8.GetBytes(presented));
    }
}
