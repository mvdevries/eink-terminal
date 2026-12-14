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
    [DisplayName("given a dictionary secret when prepared for the script then it becomes an object")]
    public async Task GivenADictionarySecretWhenPreparedForTheScriptThenItBecomesAnObject()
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
    [DisplayName("given a broken dictionary secret when prepared for the script then it becomes an empty object")]
    public async Task GivenABrokenDictionarySecretWhenPreparedForTheScriptThenItBecomesAnEmptyObject()
    {
        var secrets = new Dictionary<string, string> { ["feeds"] = "not json" };

        using var document = AppSecretValues.ForScript(secrets, Schema);

        await Assert.That(document.RootElement.GetProperty("feeds").EnumerateObject().Count()).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given secrets outside the schema when revealed then only schema secrets are returned")]
    public async Task GivenSecretsOutsideTheSchemaWhenRevealedThenOnlySchemaSecretsAreReturned()
    {
        var secrets = new Dictionary<string, string> { ["token"] = "generic-token", ["legacy"] = "old" };

        var revealed = AppSecretValues.ForSchema(secrets, Schema);

        await Assert.That(revealed.Keys.ToList()).IsEquivalentTo(["token"]);
    }
}
