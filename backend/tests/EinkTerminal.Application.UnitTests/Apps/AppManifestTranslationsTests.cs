using System.Text.Json;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Application.UnitTests.Apps;

public sealed class AppManifestTranslationsTests
{
    private const string Manifest = """
        {
          "name": "Weather",
          "views": [{ "key": "full", "name": "Full screen" }, { "key": "half", "name": "Half screen" }],
          "settings": [{ "key": "location", "label": "Location" }],
          "secrets": [{ "key": "apiKey", "label": "API key" }],
          "translations": {
            "nl": {
              "name": "Weer",
              "views": { "full": "Volledig scherm" },
              "settings": { "location": "Locatie" }
            }
          }
        }
        """;

    [Test]
    [DisplayName("given dutch when reading the name then the translated name is returned")]
    public async Task GivenDutchWhenReadingTheNameThenTheTranslatedNameIsReturned()
    {
        using var manifest = JsonDocument.Parse(Manifest);

        var name = AppManifestTranslations.Name(manifest.RootElement, "nl");

        await Assert.That(name).IsEqualTo("Weer");
    }

    [Test]
    [DisplayName("given english when reading the name then the base name is returned")]
    public async Task GivenEnglishWhenReadingTheNameThenTheBaseNameIsReturned()
    {
        using var manifest = JsonDocument.Parse(Manifest);

        var name = AppManifestTranslations.Name(manifest.RootElement, "en");

        await Assert.That(name).IsEqualTo("Weather");
    }

    [Test]
    [DisplayName("given dutch when reading view names then missing translations fall back to the base name")]
    public async Task GivenDutchWhenReadingViewNamesThenMissingTranslationsFallBackToTheBaseName()
    {
        using var manifest = JsonDocument.Parse(Manifest);

        var names = AppManifestTranslations.ViewNames(manifest.RootElement, "nl");

        await Assert.That(names["full"]).IsEqualTo("Volledig scherm");
        await Assert.That(names["half"]).IsEqualTo("Half screen");
    }

    [Test]
    [DisplayName("given dutch when reading field labels then translated and base labels are returned")]
    public async Task GivenDutchWhenReadingFieldLabelsThenTranslatedAndBaseLabelsAreReturned()
    {
        using var manifest = JsonDocument.Parse(Manifest);

        var settings = AppManifestSchema.ReadSettings(manifest.RootElement, "nl");
        var secrets = AppManifestSchema.ReadSecrets(manifest.RootElement, "nl");

        await Assert.That(settings[0].Label).IsEqualTo("Locatie");
        await Assert.That(secrets[0].Label).IsEqualTo("API key");
    }
}
