using EinkTerminal.Infrastructure.Apps.Manifest;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppManifestReaderTests
{
    [Test]
    [DisplayName("given a valid manifest json when read then it parses the fields")]
    public async Task GivenAValidManifestJsonWhenReadThenItParsesTheFields()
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
    [DisplayName("given malformed json when read then it fails as unreadable")]
    public async Task GivenMalformedJsonWhenReadThenItFailsAsUnreadable()
    {
        var result = AppManifestReader.Read("{ not valid json ");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.unreadable");
    }

    [Test]
    [DisplayName("given empty text when read then it fails as unreadable")]
    public async Task GivenEmptyTextWhenReadThenItFailsAsUnreadable()
    {
        var result = AppManifestReader.Read("   ");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("app.manifest.unreadable");
    }
}
