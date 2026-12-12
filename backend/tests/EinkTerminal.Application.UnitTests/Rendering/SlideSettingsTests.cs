using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SlideSettingsTests
{
    private static readonly IReadOnlyList<AppFieldModel> Schema =
    [
        Field("color", "\"blue\""),
        Field("units", "\"metric\""),
    ];

    [Test]
    public async Task Given_only_a_schema_default_when_computing_then_the_default_is_used()
    {
        var effective = SlideSettings.Effective(null, null, Schema);

        await Assert.That(effective.RootElement.GetProperty("color").GetString()).IsEqualTo("blue");
    }

    [Test]
    public async Task Given_an_app_override_when_computing_then_the_app_value_replaces_the_default()
    {
        var app = Parse("{\"color\":\"green\"}");

        var effective = SlideSettings.Effective(app, null, Schema);

        await Assert.That(effective.RootElement.GetProperty("color").GetString()).IsEqualTo("green");
    }

    [Test]
    public async Task Given_a_placement_override_when_computing_then_it_wins_over_the_app_value()
    {
        var app = Parse("{\"color\":\"green\",\"units\":\"imperial\"}");
        var placement = Parse("{\"color\":\"red\"}");

        var effective = SlideSettings.Effective(app, placement, Schema);

        await Assert.That(effective.RootElement.GetProperty("color").GetString()).IsEqualTo("red");
        await Assert.That(effective.RootElement.GetProperty("units").GetString()).IsEqualTo("imperial");
    }

    [Test]
    public async Task Given_identical_inputs_when_hashing_then_the_hash_is_stable()
    {
        var app = Parse("{\"color\":\"green\"}");

        var first = SlideSettings.Hash(SlideSettings.Effective(app, null, Schema));
        var second = SlideSettings.Hash(SlideSettings.Effective(app, null, Schema));

        await Assert.That(first).IsEqualTo(second);
    }

    [Test]
    public async Task Given_different_settings_when_hashing_then_the_hash_differs()
    {
        var first = SlideSettings.Hash(SlideSettings.Effective(Parse("{\"color\":\"green\"}"), null, Schema));
        var second = SlideSettings.Hash(SlideSettings.Effective(Parse("{\"color\":\"red\"}"), null, Schema));

        await Assert.That(first).IsNotEqualTo(second);
    }

    private static AppFieldModel Field(string key, string defaultJson) =>
        new(key, key, "string", false, Parse(defaultJson), null, null, null);

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;
}
