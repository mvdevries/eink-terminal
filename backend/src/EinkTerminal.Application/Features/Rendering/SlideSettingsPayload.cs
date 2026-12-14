using System.Buffers;
using System.Text;
using System.Text.Json;

namespace EinkTerminal.Application.Features.Rendering;

public static class SlideSettingsPayload
{
    public static string Build(JsonDocument settings, JsonDocument data) => Build(settings, data, null);

    public static string Build(JsonDocument settings, JsonDocument data, DeviceScreenState? deviceState)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WritePropertyName("settings");
            settings.RootElement.WriteTo(writer);
            writer.WritePropertyName("data");
            data.RootElement.WriteTo(writer);
            if (deviceState is not null)
            {
                writer.WritePropertyName("deviceState");
                writer.WriteRawValue(deviceState.ToJson());
            }

            writer.WriteEndObject();
        }

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}
