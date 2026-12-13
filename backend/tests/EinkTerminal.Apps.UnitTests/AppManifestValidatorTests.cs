using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Infrastructure.Apps.Manifest;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppManifestValidatorTests
{
    private static AppManifestValidator Validator() => new(TestData.Options());

    [Test]
    public async Task given_a_valid_manifest_when_validated_then_it_succeeds()
    {
        var result = Validator().Validate(TestData.ValidManifest());

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Slug).IsEqualTo("weather");
        await Assert.That(result.Value.Views[0].Template).IsEqualTo(Template.Full);
        await Assert.That(result.Value.DataTtlSeconds).IsEqualTo(600);
    }

    [Test]
    public async Task given_a_manifest_without_slug_when_validated_then_it_reports_the_missing_field()
    {
        var manifest = TestData.ValidManifest() with { Slug = null };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_missing");
    }

    [Test]
    public async Task given_a_manifest_without_views_when_validated_then_it_fails()
    {
        var manifest = TestData.ValidManifest() with { Views = [] };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_missing");
    }

    [Test]
    public async Task given_a_file_that_escapes_the_app_when_validated_then_it_is_rejected()
    {
        var manifest = TestData.ValidManifest() with { Files = ["../../etc/passwd", "views/full.html", "data.js"] };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.file.path_unsafe");
    }

    [Test]
    public async Task given_a_disallowed_file_type_when_validated_then_it_is_rejected()
    {
        var manifest = TestData.ValidManifest() with { Files = ["views/full.html", "data.js", "payload.exe"] };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.file.type_not_allowed");
    }

    [Test]
    public async Task given_a_view_entry_not_in_the_file_list_when_validated_then_it_reports_the_missing_file()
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
    public async Task given_an_unknown_template_when_validated_then_it_is_invalid()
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
    public async Task given_a_data_entry_not_in_the_file_list_when_validated_then_it_fails()
    {
        var manifest = TestData.ValidManifest() with { Data = new ManifestData { Entry = "missing.js" } };

        var result = Validator().Validate(manifest);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.file.missing");
    }

    [Test]
    public async Task given_an_unknown_setting_type_when_validated_then_it_is_invalid()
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
    public async Task given_a_dictionary_setting_and_secret_when_validated_then_it_is_valid()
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
    public async Task given_an_unknown_secret_type_when_validated_then_it_is_invalid()
    {
        var manifest = TestData.ValidManifest() with
        {
            Secrets = [new ManifestField { Key = "feeds", Type = "number" }],
        };

        var result = Validator().Validate(manifest);

        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.field_invalid");
    }

    [Test]
    public async Task given_a_host_setting_that_is_a_text_setting_when_validated_then_it_is_valid()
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
    public async Task given_a_host_setting_that_does_not_exist_when_validated_then_it_is_invalid()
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
}
