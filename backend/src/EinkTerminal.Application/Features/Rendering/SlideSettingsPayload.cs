using System.Buffers;
using System.Text;
using System.Text.Json;

namespace EinkTerminal.Application.Features.Rendering;

public static class SlideSettingsPayload
{
    public static string Build(JsonDocument settings, JsonDocument data)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WritePropertyName("settings");
            settings.RootElement.WriteTo(writer);
            writer.WritePropertyName("data");
            data.RootElement.WriteTo(writer);
            writer.WriteEndObject();
        }

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}
