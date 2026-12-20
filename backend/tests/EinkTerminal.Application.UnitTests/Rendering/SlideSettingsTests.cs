using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SlideSettingsTests
{
    [Test]
    [DisplayName("given a placement locale when computing then the display language wins")]
    public async Task GivenAPlacementLocaleWhenComputingThenTheDisplayLanguageWins()
    {
        var placement = Parse("{\"locale\":\"de\"}");

        var effective = SlideSettings.Effective(null, placement, Schema, "nl");

        await Assert.That(effective.RootElement.GetProperty("locale").GetString()).IsEqualTo("nl");
    }

    private static readonly IReadOnlyList<AppFieldModel> Schema =
    [
        Field("color", "\"blue\""),
        Field("units", "\"metric\""),
    ];

    [Test]
    [DisplayName("given only a schema default when computing then the default is used")]
    public async Task GivenOnlyASchemaDefaultWhenComputingThenTheDefaultIsUsed()
    {
        var effective = SlideSettings.Effective(null, null, Schema, "en");

        await Assert.That(effective.RootElement.GetProperty("color").GetString()).IsEqualTo("blue");
    }

    [Test]
    [DisplayName("given an app override when computing then the app value replaces the default")]
    public async Task GivenAnAppOverrideWhenComputingThenTheAppValueReplacesTheDefault()
    {
        var app = Parse("{\"color\":\"green\"}");

        var effective = SlideSettings.Effective(app, null, Schema, "en");

        await Assert.That(effective.RootElement.GetProperty("color").GetString()).IsEqualTo("green");
    }

    [Test]
    [DisplayName("given a placement override when computing then it wins over the app value")]
    public async Task GivenAPlacementOverrideWhenComputingThenItWinsOverTheAppValue()
    {
        var app = Parse("{\"color\":\"green\",\"units\":\"imperial\"}");
        var placement = Parse("{\"color\":\"red\"}");

        var effective = SlideSettings.Effective(app, placement, Schema, "en");

        await Assert.That(effective.RootElement.GetProperty("color").GetString()).IsEqualTo("red");
        await Assert.That(effective.RootElement.GetProperty("units").GetString()).IsEqualTo("imperial");
    }

    [Test]
    [DisplayName("given identical inputs when hashing then the hash is stable")]
    public async Task GivenIdenticalInputsWhenHashingThenTheHashIsStable()
    {
        var app = Parse("{\"color\":\"green\"}");

        var first = SlideSettings.Hash(SlideSettings.Effective(app, null, Schema, "en"));
        var second = SlideSettings.Hash(SlideSettings.Effective(app, null, Schema, "en"));

        await Assert.That(first).IsEqualTo(second);
    }

    [Test]
    [DisplayName("given different settings when hashing then the hash differs")]
    public async Task GivenDifferentSettingsWhenHashingThenTheHashDiffers()
    {
        var first = SlideSettings.Hash(SlideSettings.Effective(Parse("{\"color\":\"green\"}"), null, Schema, "en"));
        var second = SlideSettings.Hash(SlideSettings.Effective(Parse("{\"color\":\"red\"}"), null, Schema, "en"));

        await Assert.That(first).IsNotEqualTo(second);
    }

    private static AppFieldModel Field(string key, string defaultJson) =>
        new(key, key, "string", false, Parse(defaultJson), null, null, null);

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;
}
