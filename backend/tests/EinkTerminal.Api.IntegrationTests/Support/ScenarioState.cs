using System.Text.Json;
using Bogus;

namespace EinkTerminal.Api.IntegrationTests.Support;

public sealed class ScenarioState(Faker faker)
{
    private JsonDocument? _json;

    public Faker Faker { get; } = faker;

    public HttpResponseMessage? Response { get; set; }

    public async Task<string> BodyAsync() => await Response!.Content.ReadAsStringAsync();

    public async Task<JsonElement> JsonAsync()
    {
        _json ??= JsonDocument.Parse(await BodyAsync());
        return _json.RootElement;
    }
}
