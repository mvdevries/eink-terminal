using System.Buffers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace EinkTerminal.Application.Features.Apps;

public static class AppSettingsJson
{
    public static JsonDocument? Prune(JsonDocument? settings, IReadOnlyList<AppFieldModel> schema)
    {
        if (settings is null)
        {
            return null;
        }

        var allowed = schema.Select(field => field.Key).ToHashSet();
        var buffer = new ArrayBufferWriter<byte>();

        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();

            foreach (var property in settings.RootElement.EnumerateObject())
            {
                if (allowed.Contains(property.Name))
                {
                    property.WriteTo(writer);
                }
            }

            writer.WriteEndObject();
        }

        return JsonDocument.Parse(buffer.WrittenMemory);
    }

    public const string LocaleKey = "locale";

    public static JsonDocument Effective(JsonElement? stored, IReadOnlyList<AppFieldModel> schema, string locale)
    {
        var values = new Dictionary<string, JsonElement>();

        foreach (var field in schema)
        {
            if (field.Default is { } def)
            {
                values[field.Key] = def;
            }
        }

        if (stored is { ValueKind: JsonValueKind.Object } storedObject)
        {
            foreach (var property in storedObject.EnumerateObject())
            {
                values[property.Name] = property.Value;
            }
        }

        values[LocaleKey] = LocaleElement(locale);

        var buffer = new ArrayBufferWriter<byte>();

        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();

            foreach (var (key, value) in values)
            {
                writer.WritePropertyName(key);
                value.WriteTo(writer);
            }

            writer.WriteEndObject();
        }

        return JsonDocument.Parse(buffer.WrittenMemory);
    }

    public static JsonElement LocaleElement(string locale) =>
        JsonSerializer.SerializeToElement(locale);

    public static string Hash(JsonDocument settings)
    {
        var json = JsonSerializer.Serialize(settings);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexStringLower(bytes);
    }
}
