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
    public async Task given_settings_with_unknown_keys_when_pruned_then_they_are_removed()
    {
        using var settings = JsonDocument.Parse("{\"location\":\"Amsterdam\",\"ghost\":true}");

        using var pruned = AppSettingsJson.Prune(settings, Schema);

        await Assert.That(pruned!.RootElement.TryGetProperty("ghost", out _)).IsFalse();
        await Assert.That(pruned.RootElement.GetProperty("location").GetString()).IsEqualTo("Amsterdam");
    }

    [Test]
    public async Task given_stored_values_when_effective_is_built_then_defaults_are_overlaid()
    {
        using var stored = JsonDocument.Parse("{\"location\":\"Amsterdam\"}");

        using var effective = AppSettingsJson.Effective(stored.RootElement, Schema);

        await Assert.That(effective.RootElement.GetProperty("location").GetString()).IsEqualTo("Amsterdam");
        await Assert.That(effective.RootElement.GetProperty("hours").GetInt32()).IsEqualTo(6);
    }

    [Test]
    public async Task given_the_same_settings_when_hashed_twice_then_the_hash_is_stable()
    {
        using var first = JsonDocument.Parse("{\"location\":\"Amsterdam\"}");
        using var second = JsonDocument.Parse("{\"location\":\"Amsterdam\"}");

        var hashOne = AppSettingsJson.Hash(first);
        var hashTwo = AppSettingsJson.Hash(second);

        await Assert.That(hashOne).IsEqualTo(hashTwo);
    }

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;
}
