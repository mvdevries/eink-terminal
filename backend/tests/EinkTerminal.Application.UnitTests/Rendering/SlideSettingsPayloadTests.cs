using System.Text.Json;
using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SlideSettingsPayloadTests
{
    [Test]
    [DisplayName("given settings and data when building then both are nested under their keys")]
    public async Task GivenSettingsAndDataWhenBuildingThenBothAreNestedUnderTheirKeys()
    {
        var settings = JsonDocument.Parse("{\"color\":\"blue\"}");
        var data = JsonDocument.Parse("{\"temp\":21}");

        var payload = SlideSettingsPayload.Build(settings, data);

        using var parsed = JsonDocument.Parse(payload);
        await Assert.That(parsed.RootElement.GetProperty("settings").GetProperty("color").GetString()).IsEqualTo("blue");
        await Assert.That(parsed.RootElement.GetProperty("data").GetProperty("temp").GetInt32()).IsEqualTo(21);
    }

    [Test]
    [DisplayName("given empty data when building then the data key is an empty object")]
    public async Task GivenEmptyDataWhenBuildingThenTheDataKeyIsAnEmptyObject()
    {
        var settings = JsonDocument.Parse("{\"color\":\"blue\"}");
        var data = JsonDocument.Parse("{}");

        var payload = SlideSettingsPayload.Build(settings, data);

        using var parsed = JsonDocument.Parse(payload);
        await Assert.That(parsed.RootElement.GetProperty("data").EnumerateObject().Any()).IsFalse();
    }

    [Test]
    [DisplayName("given a state when building the payload then it is added next to settings and data")]
    public async Task GivenAStateWhenBuildingThePayloadThenItIsAddedNextToSettingsAndData()
    {
        using var settings = JsonDocument.Parse("{\"units\":\"metric\"}");
        using var data = JsonDocument.Parse("{\"temperature\":12}");

        using var payload = JsonDocument.Parse(SlideSettingsPayload.Build(settings, data, DeviceScreenStateTests.Sample));

        await Assert.That(payload.RootElement.GetProperty("deviceState").GetProperty("state").GetString()).IsEqualTo("sleeping");
        await Assert.That(payload.RootElement.GetProperty("data").GetProperty("temperature").GetInt32()).IsEqualTo(12);
    }

    [Test]
    [DisplayName("given no state when building the payload then there is no device state")]
    public async Task GivenNoStateWhenBuildingThePayloadThenThereIsNoDeviceState()
    {
        using var settings = JsonDocument.Parse("{}");
        using var data = JsonDocument.Parse("{}");

        using var payload = JsonDocument.Parse(SlideSettingsPayload.Build(settings, data, null));

        await Assert.That(payload.RootElement.TryGetProperty("deviceState", out _)).IsFalse();
    }
}
