using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppSecretValuesTests
{
    private static readonly IReadOnlyList<AppFieldModel> Schema =
    [
        new AppFieldModel("token", "Token", "string", false, null, null, null, null),
        new AppFieldModel("feeds", "Feeds", "dictionary", false, null, null, null, null),
    ];

    [Test]
    public async Task given_a_dictionary_secret_when_prepared_for_the_script_then_it_becomes_an_object()
    {
        var secrets = new Dictionary<string, string>
        {
            ["token"] = "generic-token",
            ["feeds"] = "{\"Work\":\"https://example.com/a.ics\"}",
        };

        using var document = AppSecretValues.ForScript(secrets, Schema);

        var root = document.RootElement;
        await Assert.That(root.GetProperty("token").GetString()).IsEqualTo("generic-token");
        await Assert.That(root.GetProperty("feeds").GetProperty("Work").GetString()).IsEqualTo("https://example.com/a.ics");
    }

    [Test]
    public async Task given_a_broken_dictionary_secret_when_prepared_for_the_script_then_it_becomes_an_empty_object()
    {
        var secrets = new Dictionary<string, string> { ["feeds"] = "not json" };

        using var document = AppSecretValues.ForScript(secrets, Schema);

        await Assert.That(document.RootElement.GetProperty("feeds").EnumerateObject().Count()).IsEqualTo(0);
    }

    [Test]
    public async Task given_secrets_outside_the_schema_when_revealed_then_only_schema_secrets_are_returned()
    {
        var secrets = new Dictionary<string, string> { ["token"] = "generic-token", ["legacy"] = "old" };

        var revealed = AppSecretValues.ForSchema(secrets, Schema);

        await Assert.That(revealed.Keys.ToList()).IsEquivalentTo(["token"]);
    }
}
