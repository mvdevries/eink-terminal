using System.Text.Json;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Application.UnitTests.Apps;

public sealed class AppManifestSchemaTests
{
    private const string Manifest = """
        {
          "views": [
            { "key": "full", "entry": "views/full.html", "preview": "previews/full.png" },
            { "key": "half", "entry": "views/half.html" }
          ]
        }
        """;

    [Test]
    [DisplayName("given a manifest when reading a view preview then only a declared preview is returned")]
    [Arguments("full", "previews/full.png")]
    [Arguments("half", null)]
    [Arguments("missing", null)]
    public async Task GivenAManifestWhenReadingAViewPreviewThenOnlyADeclaredPreviewIsReturned(string key, string? expected)
    {
        using var manifest = JsonDocument.Parse(Manifest);

        var preview = AppManifestSchema.ReadViewPreview(manifest.RootElement, key);

        await Assert.That(preview).IsEqualTo(expected);
    }
}
