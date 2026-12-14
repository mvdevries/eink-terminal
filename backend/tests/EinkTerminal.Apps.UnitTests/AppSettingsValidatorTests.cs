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
    [DisplayName("given valid settings when validated then it succeeds")]
    public async Task GivenValidSettingsWhenValidatedThenItSucceeds()
    {
        var settings = Parse("{\"location\":\"Amsterdam\",\"hours\":6}");

        var result = AppSettingsValidator.Validate(settings, Schema);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given a missing required setting when validated then it fails")]
    public async Task GivenAMissingRequiredSettingWhenValidatedThenItFails()
    {
        var settings = Parse("{\"hours\":6}");

        var result = AppSettingsValidator.Validate(settings, Schema);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.setting.required");
    }

    [Test]
    [DisplayName("given a value out of range when validated then it fails")]
    public async Task GivenAValueOutOfRangeWhenValidatedThenItFails()
    {
        var settings = Parse("{\"location\":\"Amsterdam\",\"hours\":99}");

        var result = AppSettingsValidator.Validate(settings, Schema);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.setting.out_of_range");
    }

    [Test]
    [DisplayName("given an unknown setting when validated then it fails")]
    public async Task GivenAnUnknownSettingWhenValidatedThenItFails()
    {
        var settings = Parse("{\"location\":\"Amsterdam\",\"ghost\":true}");

        var result = AppSettingsValidator.Validate(settings, Schema);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.setting.unknown");
    }

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;
}
