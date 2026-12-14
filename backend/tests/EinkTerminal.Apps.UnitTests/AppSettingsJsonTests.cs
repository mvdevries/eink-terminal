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

        using var effective = AppSettingsJson.Effective(stored.RootElement, Schema);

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

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;
}
