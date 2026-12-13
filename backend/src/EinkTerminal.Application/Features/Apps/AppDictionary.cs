using System.Text.Json;

namespace EinkTerminal.Application.Features.Apps;

public static class AppDictionary
{
    public const string FieldType = "dictionary";

    public static bool IsDictionaryField(AppFieldModel field) => field.Type == FieldType;

    public static bool IsValid(JsonElement value) =>
        value.ValueKind == JsonValueKind.Object
        && value.EnumerateObject().All(entry => entry.Value.ValueKind == JsonValueKind.String && entry.Name.Trim().Length > 0);

    public static bool IsValidText(string text)
    {
        try
        {
            using var document = JsonDocument.Parse(text);
            return IsValid(document.RootElement);
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
