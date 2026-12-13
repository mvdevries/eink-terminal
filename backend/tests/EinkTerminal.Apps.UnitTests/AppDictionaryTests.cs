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
    [Arguments("{}")]
    [Arguments("{\"Work\":\"https://example.com/a.ics\",\"Home\":\"https://example.com/b.ics\"}")]
    public async Task given_names_with_text_values_when_checked_then_it_is_a_valid_dictionary(string json)
    {
        var valid = AppDictionary.IsValidText(json);

        await Assert.That(valid).IsTrue();
    }

    [Test]
    [Arguments("[]")]
    [Arguments("\"text\"")]
    [Arguments("{\"Work\":42}")]
    [Arguments("{\" \":\"https://example.com/a.ics\"}")]
    [Arguments("not json")]
    public async Task given_anything_else_when_checked_then_it_is_not_a_valid_dictionary(string json)
    {
        var valid = AppDictionary.IsValidText(json);

        await Assert.That(valid).IsFalse();
    }

    [Test]
    public async Task given_a_dictionary_setting_with_a_number_value_when_validated_then_it_fails()
    {
        using var settings = JsonDocument.Parse("{\"feeds\":{\"Work\":1}}");

        var result = AppSettingsValidator.Validate(settings.RootElement, Schema);

        await Assert.That(result.Error.Code).IsEqualTo("app.setting.dictionary_invalid");
    }

    [Test]
    public async Task given_a_valid_dictionary_setting_when_validated_then_it_succeeds()
    {
        using var settings = JsonDocument.Parse("{\"feeds\":{\"Work\":\"https://example.com/a.ics\"}}");

        var result = AppSettingsValidator.Validate(settings.RootElement, Schema);

        await Assert.That(result.IsSuccess).IsTrue();
    }
}
