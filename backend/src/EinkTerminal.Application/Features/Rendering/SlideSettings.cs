using System.Buffers;
using System.Text.Json;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Application.Features.Rendering;

public static class SlideSettings
{
    public static JsonDocument Effective(
        JsonElement? appSettings,
        JsonElement? placementSettings,
        IReadOnlyList<AppFieldModel> schema,
        string locale)
    {
        var values = new SortedDictionary<string, JsonElement>(StringComparer.Ordinal);

        foreach (var field in schema)
        {
            if (field.Default is { } def)
            {
                values[field.Key] = def;
            }
        }

        Overlay(values, appSettings);
        Overlay(values, placementSettings);
        values[AppSettingsJson.LocaleKey] = AppSettingsJson.LocaleElement(locale);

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

    public static string Hash(JsonDocument settings) => AppSettingsJson.Hash(settings);

    private static void Overlay(SortedDictionary<string, JsonElement> values, JsonElement? source)
    {
        if (source is { ValueKind: JsonValueKind.Object } element)
        {
            foreach (var property in element.EnumerateObject())
            {
                values[property.Name] = property.Value;
            }
        }
    }
}
