using System.Text.Json;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppSettingsJsonTests
{
    private static readonly IReadOnlyList<AppFieldModel> Schema =
    [
        new AppFieldModel("location", "Location", "string", true, Parse("\"Amsterdam\""), null, null, null),
        new AppFieldModel("hours", "Hours", "number", false, Parse("6"), null, null, null),
    ];

    [Test]
    [DisplayName("given settings with unknown keys when pruned then they are removed")]
    public async Task GivenSettingsWithUnknownKeysWhenPrunedThenTheyAreRemoved()
    {
        using var settings = JsonDocument.Parse("{\"location\":\"Amsterdam\",\"ghost\":true}");

        using var pruned = AppSettingsJson.Prune(settings, Schema);

        await Assert.That(pruned!.RootElement.TryGetProperty("ghost", out _)).IsFalse();
        await Assert.That(pruned.RootElement.GetProperty("location").GetString()).IsEqualTo("Amsterdam");
    }

    [Test]
    [DisplayName("given stored values when effective is built then defaults are overlaid")]
    public async Task GivenStoredValuesWhenEffectiveIsBuiltThenDefaultsAreOverlaid()
    {
        using var stored = JsonDocument.Parse("{\"location\":\"Amsterdam\"}");

        using var effective = AppSettingsJson.Effective(stored.RootElement, Schema, "en");

        await Assert.That(effective.RootElement.GetProperty("location").GetString()).IsEqualTo("Amsterdam");
        await Assert.That(effective.RootElement.GetProperty("hours").GetInt32()).IsEqualTo(6);
    }

    [Test]
    [DisplayName("given the same settings when hashed twice then the hash is stable")]
    public async Task GivenTheSameSettingsWhenHashedTwiceThenTheHashIsStable()
    {
        using var first = JsonDocument.Parse("{\"location\":\"Amsterdam\"}");
        using var second = JsonDocument.Parse("{\"location\":\"Amsterdam\"}");

        var hashOne = AppSettingsJson.Hash(first);
        var hashTwo = AppSettingsJson.Hash(second);

        await Assert.That(hashOne).IsEqualTo(hashTwo);
    }

    [Test]
    [DisplayName("given a display language when effective is built then it carries the locale")]
    public async Task GivenADisplayLanguageWhenEffectiveIsBuiltThenItCarriesTheLocale()
    {
        using var effective = AppSettingsJson.Effective(null, Schema, "nl");

        await Assert.That(effective.RootElement.GetProperty("locale").GetString()).IsEqualTo("nl");
    }

    [Test]
    [DisplayName("given a stored locale when effective is built then the display language wins")]
    public async Task GivenAStoredLocaleWhenEffectiveIsBuiltThenTheDisplayLanguageWins()
    {
        using var stored = JsonDocument.Parse("{\"locale\":\"de\"}");

        using var effective = AppSettingsJson.Effective(stored.RootElement, Schema, "en");

        await Assert.That(effective.RootElement.GetProperty("locale").GetString()).IsEqualTo("en");
    }

    [Test]
    [DisplayName("given two display languages when hashed then the hashes differ")]
    public async Task GivenTwoDisplayLanguagesWhenHashedThenTheHashesDiffer()
    {
        using var english = AppSettingsJson.Effective(null, Schema, "en");
        using var dutch = AppSettingsJson.Effective(null, Schema, "nl");

        await Assert.That(AppSettingsJson.Hash(english)).IsNotEqualTo(AppSettingsJson.Hash(dutch));
    }

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;
}
