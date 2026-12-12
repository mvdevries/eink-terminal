using System.Text.Json;

namespace EinkTerminal.Infrastructure.Apps.Scripting;

internal static class AppDataHeaders
{
    private const string TokenSymbols = "!#$%&'*+-.^_`|~";

    private static readonly IReadOnlyDictionary<string, string> None =
        new Dictionary<string, string>(0);

    public static IReadOnlyDictionary<string, string> Parse(string? headersJson)
    {
        if (string.IsNullOrWhiteSpace(headersJson))
        {
            return None;
        }

        var raw = Deserialize(headersJson);

        if (raw is null || raw.Count == 0)
        {
            return None;
        }

        var result = new Dictionary<string, string>(raw.Count, StringComparer.OrdinalIgnoreCase);

        foreach (var (name, element) in raw)
        {
            if (element.ValueKind != JsonValueKind.String)
            {
                throw new AppDataHeaderException(name);
            }

            var value = element.GetString() ?? string.Empty;

            if (!IsValidName(name) || !IsValidValue(value))
            {
                throw new AppDataHeaderException(name);
            }

            result[name] = value;
        }

        return result;
    }

    private static Dictionary<string, JsonElement>? Deserialize(string headersJson)
    {
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(headersJson);
        }
        catch (JsonException)
        {
            throw new AppDataHeaderException("headers");
        }
    }

    private static bool IsValidName(string name)
    {
        if (name.Length == 0)
        {
            return false;
        }

        foreach (var character in name)
        {
            if (!IsTokenCharacter(character))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsTokenCharacter(char character) =>
        (character >= 'a' && character <= 'z')
        || (character >= 'A' && character <= 'Z')
        || (character >= '0' && character <= '9')
        || TokenSymbols.IndexOf(character) >= 0;

    private static bool IsValidValue(string value)
    {
        foreach (var character in value)
        {
            if (character < 0x20 || character == 0x7F)
            {
                return false;
            }
        }

        return true;
    }
}
