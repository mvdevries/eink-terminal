using System.Text;

namespace EinkTerminal.Application.Features.Devices;

public static class WakeSource
{
    public const string ButtonPress = "EXT1";
    public const string Missing = "(none)";

    private const int MaxLoggedLength = 32;

    public static bool IsButtonPress(string? updateSource) =>
        string.Equals(updateSource?.Trim(), ButtonPress, StringComparison.OrdinalIgnoreCase);

    public static string ForLog(string? updateSource)
    {
        if (string.IsNullOrEmpty(updateSource))
        {
            return Missing;
        }

        var builder = new StringBuilder(Math.Min(updateSource.Length, MaxLoggedLength));
        foreach (var character in updateSource.Take(MaxLoggedLength))
        {
            builder.Append(char.IsControl(character) ? '?' : character);
        }

        return builder.ToString();
    }
}
