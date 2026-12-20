using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Infrastructure.Apps.Manifest;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppManifestValidatorTests
{
    private static AppManifestValidator Validator() => new(TestData.Options());

    [Test]
    [DisplayName("given a valid manifest when validated then it succeeds")]
    public async Task GivenAValidManifestWhenValidatedThenItSucceeds()
    {
        var result = Validator().Validate(TestData.ValidManifest());

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Slug).IsEqualTo("weather");
        await Assert.That(result.Value.Views[0].Template).IsEqualTo(Template.Full);
        await Assert.That(result.Value.DataTtlSeconds).IsEqualTo(600);
    }

    [Test]
    [DisplayName("given a manifest without slug when validated then it reports the missing field")]
    public async Task GivenAManifestWithoutSlugWhenValidatedThenItReportsTheMissingField()
    {
        var manifest = TestData.ValidManifest() with { Slug = null };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_missing");
    }

    [Test]
    [DisplayName("given a manifest without views when validated then it fails")]
    public async Task GivenAManifestWithoutViewsWhenValidatedThenItFails()
    {
        var manifest = TestData.ValidManifest() with { Views = [] };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_missing");
    }

    [Test]
    [DisplayName("given a file that escapes the app when validated then it is rejected")]
    public async Task GivenAFileThatEscapesTheAppWhenValidatedThenItIsRejected()
    {
        var manifest = TestData.ValidManifest() with { Files = ["../../etc/passwd", "views/full.html", "data.js"] };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.file.path_unsafe");
    }

    [Test]
    [DisplayName("given a disallowed file type when validated then it is rejected")]
    public async Task GivenADisallowedFileTypeWhenValidatedThenItIsRejected()
    {
        var manifest = TestData.ValidManifest() with { Files = ["views/full.html", "data.js", "payload.exe"] };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.file.type_not_allowed");
    }

    [Test]
    [DisplayName("given a view entry not in the file list when validated then it reports the missing file")]
    public async Task GivenAViewEntryNotInTheFileListWhenValidatedThenItReportsTheMissingFile()
    {
        var manifest = TestData.ValidManifest() with
        {
            Views = [new ManifestView { Key = "full", Name = "Full", Template = "full", Entry = "views/missing.html" }],
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.file.missing");
    }

    [Test]
    [DisplayName("given a view preview when validated then only a listed png is accepted")]
    [Arguments("views/preview.png", true, "")]
    [Arguments("views/missing.png", false, "app.file.missing")]
    [Arguments("views/full.html", false, "app.manifest.field_invalid")]
    public async Task GivenAViewPreviewWhenValidatedThenOnlyAListedPngIsAccepted(string preview, bool accepted, string code)
    {
        var manifest = TestData.ValidManifest() with
        {
            Views = [new ManifestView { Key = "full", Name = "Full", Template = "full", Entry = "views/full.html", Preview = preview }],
            Files = ["views/full.html", "views/preview.png", "data.js"],
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsSuccess).IsEqualTo(accepted);
        if (!accepted)
        {
            await Assert.That(result.Error.Code).IsEqualTo(code);
        }
    }

    [Test]
    [DisplayName("given an unknown template when validated then it is invalid")]
    public async Task GivenAnUnknownTemplateWhenValidatedThenItIsInvalid()
    {
        var manifest = TestData.ValidManifest() with
        {
            Views = [new ManifestView { Key = "full", Name = "Full", Template = "panorama", Entry = "views/full.html" }],
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_invalid");
    }

    [Test]
    [DisplayName("given a data entry not in the file list when validated then it fails")]
    public async Task GivenADataEntryNotInTheFileListWhenValidatedThenItFails()
    {
        var manifest = TestData.ValidManifest() with { Data = new ManifestData { Entry = "missing.js" } };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.file.missing");
    }

    [Test]
    [DisplayName("given an unknown setting type when validated then it is invalid")]
    public async Task GivenAnUnknownSettingTypeWhenValidatedThenItIsInvalid()
    {
        var manifest = TestData.ValidManifest() with
        {
            Settings = [new ManifestField { Key = "x", Type = "colorpicker" }],
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_invalid");
    }

    [Test]
    [DisplayName("given a dictionary setting and secret when validated then it is valid")]
    public async Task GivenADictionarySettingAndSecretWhenValidatedThenItIsValid()
    {
        var manifest = TestData.ValidManifest() with
        {
            Settings = [new ManifestField { Key = "labels", Type = "dictionary" }],
            Secrets = [new ManifestField { Key = "feeds", Type = "dictionary" }],
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given an unknown secret type when validated then it is invalid")]
    public async Task GivenAnUnknownSecretTypeWhenValidatedThenItIsInvalid()
    {
        var manifest = TestData.ValidManifest() with
        {
            Secrets = [new ManifestField { Key = "feeds", Type = "number" }],
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_invalid");
    }

    [Test]
    [DisplayName("given a host setting that is a text setting when validated then it is valid")]
    public async Task GivenAHostSettingThatIsATextSettingWhenValidatedThenItIsValid()
    {
        var valid = TestData.ValidManifest();
        var manifest = valid with
        {
            Settings = [new ManifestField { Key = "hub", Type = "string" }],
            Data = (valid.Data ?? new ManifestData()) with { AllowedHostSettings = ["hub"] },
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given a host setting that does not exist when validated then it is invalid")]
    public async Task GivenAHostSettingThatDoesNotExistWhenValidatedThenItIsInvalid()
    {
        var valid = TestData.ValidManifest();
        var manifest = valid with
        {
            Data = (valid.Data ?? new ManifestData()) with { AllowedHostSettings = ["missing"] },
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_invalid");
    }

    [Test]
    [DisplayName("given a dutch translation of known keys when validated then it is valid")]
    public async Task GivenADutchTranslationOfKnownKeysWhenValidatedThenItIsValid()
    {
        var manifest = TestData.ValidManifest() with
        {
            Translations = new Dictionary<string, ManifestTranslation>
            {
                ["nl"] = new()
                {
                    Name = "Weer",
                    Views = new Dictionary<string, string> { ["full"] = "Volledig" },
                    Settings = new Dictionary<string, string> { ["location"] = "Locatie" },
                    Secrets = new Dictionary<string, string> { ["apiKey"] = "API-sleutel" },
                },
            },
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given a translation for an unsupported language when validated then it is rejected")]
    [Arguments("en")]
    [Arguments("de")]
    public async Task GivenATranslationForAnUnsupportedLanguageWhenValidatedThenItIsRejected(string language)
    {
        var manifest = TestData.ValidManifest() with
        {
            Translations = new Dictionary<string, ManifestTranslation> { [language] = new() { Name = "Weather" } },
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_invalid");
    }

    [Test]
    [DisplayName("given a translation of an unknown setting when validated then it is rejected")]
    public async Task GivenATranslationOfAnUnknownSettingWhenValidatedThenItIsRejected()
    {
        var manifest = TestData.ValidManifest() with
        {
            Translations = new Dictionary<string, ManifestTranslation>
            {
                ["nl"] = new() { Settings = new Dictionary<string, string> { ["unknown"] = "Onbekend" } },
            },
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_invalid");
    }

    [Test]
    [DisplayName("given a setting with the reserved locale key when validated then it is rejected")]
    public async Task GivenASettingWithTheReservedLocaleKeyWhenValidatedThenItIsRejected()
    {
        var manifest = TestData.ValidManifest() with
        {
            Settings = [new ManifestField { Key = "locale", Label = "Locale", Type = "string" }],
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_invalid");
    }
}
