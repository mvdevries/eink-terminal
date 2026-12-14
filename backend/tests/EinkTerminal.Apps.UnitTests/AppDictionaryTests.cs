using System.Text.Json;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppDictionaryTests
{
    private static readonly IReadOnlyList<AppFieldModel> Schema =
    [
        new AppFieldModel("feeds", "Feeds", "dictionary", false, null, null, null, null),
    ];

    [Test]
    [DisplayName("given names with text values when checked then it is a valid dictionary")]
    [Arguments("{}")]
    [Arguments("{\"Work\":\"https://example.com/a.ics\",\"Home\":\"https://example.com/b.ics\"}")]
    public async Task GivenNamesWithTextValuesWhenCheckedThenItIsAValidDictionary(string json)
    {
        var valid = AppDictionary.IsValidText(json);

        await Assert.That(valid).IsTrue();
    }

    [Test]
    [DisplayName("given anything else when checked then it is not a valid dictionary")]
    [Arguments("[]")]
    [Arguments("\"text\"")]
    [Arguments("{\"Work\":42}")]
    [Arguments("{\" \":\"https://example.com/a.ics\"}")]
    [Arguments("not json")]
    public async Task GivenAnythingElseWhenCheckedThenItIsNotAValidDictionary(string json)
    {
        var valid = AppDictionary.IsValidText(json);

        await Assert.That(valid).IsFalse();
    }

    [Test]
    [DisplayName("given a dictionary setting with a number value when validated then it fails")]
    public async Task GivenADictionarySettingWithANumberValueWhenValidatedThenItFails()
    {
        using var settings = JsonDocument.Parse("{\"feeds\":{\"Work\":1}}");

        var result = AppSettingsValidator.Validate(settings.RootElement, Schema);

        await Assert.That(result.Error.Code).IsEqualTo("app.setting.dictionary_invalid");
    }

    [Test]
    [DisplayName("given a valid dictionary setting when validated then it succeeds")]
    public async Task GivenAValidDictionarySettingWhenValidatedThenItSucceeds()
    {
        using var settings = JsonDocument.Parse("{\"feeds\":{\"Work\":\"https://example.com/a.ics\"}}");

        var result = AppSettingsValidator.Validate(settings.RootElement, Schema);

        await Assert.That(result.IsSuccess).IsTrue();
    }
}
