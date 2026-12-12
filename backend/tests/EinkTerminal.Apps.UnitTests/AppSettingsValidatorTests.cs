using System.Text.Json;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppSettingsValidatorTests
{
    private static readonly IReadOnlyList<AppFieldModel> Schema =
    [
        new AppFieldModel("location", "Location", "string", true, null, null, null, null),
        new AppFieldModel("hours", "Hours", "number", false, null, null, 1, 24),
    ];

    [Test]
    public async Task given_valid_settings_when_validated_then_it_succeeds()
    {
        var settings = Parse("{\"location\":\"Amsterdam\",\"hours\":6}");

        var result = AppSettingsValidator.Validate(settings, Schema);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task given_a_missing_required_setting_when_validated_then_it_fails()
    {
        var settings = Parse("{\"hours\":6}");

        var result = AppSettingsValidator.Validate(settings, Schema);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.setting.required");
    }

    [Test]
    public async Task given_a_value_out_of_range_when_validated_then_it_fails()
    {
        var settings = Parse("{\"location\":\"Amsterdam\",\"hours\":99}");

        var result = AppSettingsValidator.Validate(settings, Schema);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.setting.out_of_range");
    }

    [Test]
    public async Task given_an_unknown_setting_when_validated_then_it_fails()
    {
        var settings = Parse("{\"location\":\"Amsterdam\",\"ghost\":true}");

        var result = AppSettingsValidator.Validate(settings, Schema);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.setting.unknown");
    }

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;
}
