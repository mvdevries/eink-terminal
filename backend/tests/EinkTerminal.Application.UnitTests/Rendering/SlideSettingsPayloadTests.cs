using System.Text.Json;
using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SlideSettingsPayloadTests
{
    [Test]
    public async Task Given_settings_and_data_when_building_then_both_are_nested_under_their_keys()
    {
        var settings = JsonDocument.Parse("{\"color\":\"blue\"}");
        var data = JsonDocument.Parse("{\"temp\":21}");

        var payload = SlideSettingsPayload.Build(settings, data);

        using var parsed = JsonDocument.Parse(payload);
        await Assert.That(parsed.RootElement.GetProperty("settings").GetProperty("color").GetString()).IsEqualTo("blue");
        await Assert.That(parsed.RootElement.GetProperty("data").GetProperty("temp").GetInt32()).IsEqualTo(21);
    }

    [Test]
    public async Task Given_empty_data_when_building_then_the_data_key_is_an_empty_object()
    {
        var settings = JsonDocument.Parse("{\"color\":\"blue\"}");
        var data = JsonDocument.Parse("{}");

        var payload = SlideSettingsPayload.Build(settings, data);

        using var parsed = JsonDocument.Parse(payload);
        await Assert.That(parsed.RootElement.GetProperty("data").EnumerateObject().Any()).IsFalse();
    }
}
