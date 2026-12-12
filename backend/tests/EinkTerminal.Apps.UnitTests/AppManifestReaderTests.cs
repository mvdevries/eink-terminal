using EinkTerminal.Infrastructure.Apps.Manifest;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppManifestReaderTests
{
    [Test]
    public async Task given_a_valid_manifest_json_when_read_then_it_parses_the_fields()
    {
        const string json = """
        { "slug": "weather", "name": "Weather", "version": "1.0.0",
          "views": [{ "key": "full", "name": "Full", "template": "full", "entry": "views/full.html" }],
          "files": ["views/full.html"] }
        """;

        var result = AppManifestReader.Read(json);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Slug).IsEqualTo("weather");
        await Assert.That(result.Value.Views!.Count).IsEqualTo(1);
    }

    [Test]
    public async Task given_malformed_json_when_read_then_it_fails_as_unreadable()
    {
        var result = AppManifestReader.Read("{ not valid json ");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.unreadable");
    }

    [Test]
    public async Task given_empty_text_when_read_then_it_fails_as_unreadable()
    {
        var result = AppManifestReader.Read("   ");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.unreadable");
    }
}
