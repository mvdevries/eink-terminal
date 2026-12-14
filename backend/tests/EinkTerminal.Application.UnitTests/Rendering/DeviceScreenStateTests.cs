using System.Text.Json;
using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class DeviceScreenStateTests
{
    public static readonly DeviceScreenState Sample = new(
        DeviceScreenState.SleepingState,
        new DateTimeOffset(2026, 12, 14, 13, 5, 0, TimeSpan.FromHours(1)),
        new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.FromHours(1)),
        new DateTimeOffset(2026, 12, 14, 14, 17, 0, TimeSpan.FromHours(1)),
        "Agenda",
        2,
        "Europe/Amsterdam");

    [Test]
    [DisplayName("given a state when serialising then the documented camel case names are used")]
    public async Task GivenAStateWhenSerialisingThenTheDocumentedCamelCaseNamesAreUsed()
    {
        using var json = JsonDocument.Parse(Sample.ToJson());
        var root = json.RootElement;

        await Assert.That(root.GetProperty("state").GetString()).IsEqualTo("sleeping");
        await Assert.That(root.GetProperty("now").GetString()).IsEqualTo("2026-12-14T13:05:00+01:00");
        await Assert.That(root.GetProperty("sleepFrom").GetString()).IsEqualTo("2026-12-14T12:00:00+01:00");
        await Assert.That(root.GetProperty("sleepUntil").GetString()).IsEqualTo("2026-12-14T14:17:00+01:00");
        await Assert.That(root.GetProperty("nextSlideName").GetString()).IsEqualTo("Agenda");
        await Assert.That(root.GetProperty("appCount").GetInt32()).IsEqualTo(2);
        await Assert.That(root.GetProperty("timeZone").GetString()).IsEqualTo("Europe/Amsterdam");
    }

    [Test]
    [DisplayName("given serialised state when parsing then it round trips")]
    public async Task GivenSerialisedStateWhenParsingThenItRoundTrips()
    {
        var parsed = DeviceScreenState.TryParse(Sample.ToJson());

        await Assert.That(parsed).IsEqualTo(Sample);
    }

    [Test]
    [DisplayName("given invalid input when parsing then no state is returned")]
    [Arguments("")]
    [Arguments("not json")]
    [Arguments("{\"state\":\"hacked\",\"now\":\"2026-12-14T13:05:00+01:00\",\"appCount\":0,\"timeZone\":\"UTC\"}")]
    [Arguments("{\"state\":\"sleeping\",\"now\":\"2026-12-14T13:05:00+01:00\",\"appCount\":-1,\"timeZone\":\"UTC\"}")]
    [Arguments("{\"state\":\"sleeping\",\"now\":\"2026-12-14T13:05:00+01:00\",\"appCount\":0}")]
    public async Task GivenInvalidInputWhenParsingThenNoStateIsReturned(string json)
    {
        var parsed = DeviceScreenState.TryParse(json);

        await Assert.That(parsed).IsNull();
    }
}
