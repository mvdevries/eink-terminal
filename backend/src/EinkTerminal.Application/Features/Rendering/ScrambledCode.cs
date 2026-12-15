using System.Numerics;

namespace EinkTerminal.Application.Features.Rendering;

public static class ScrambledCode
{
    private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyz";
    private const long Multiplier = 1_000_003;
    private const long Offset = 7_919;

    public static long Capacity(int width) => (long)BigInteger.Pow(Alphabet.Length, width);

    public static string Encode(long number, int width)
    {
        var capacity = Capacity(width);
        ArgumentOutOfRangeException.ThrowIfNegative(number);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(number, capacity);
        var scrambled = (long)((new BigInteger(number) * Multiplier + Offset) % capacity);
        return ToBase36(scrambled, width);
    }

    private static string ToBase36(long value, int width)
    {
        var characters = new char[width];
        for (var position = width - 1; position >= 0; position--)
        {
            characters[position] = Alphabet[(int)(value % Alphabet.Length)];
            value /= Alphabet.Length;
        }

        return new string(characters);
    }
}
