using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Api.IntegrationTests.Support;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Devices;

[Binding]
public sealed class DeviceImageSteps(ApiClient api, ScenarioState state, EinkTerminalApi app)
{
    private byte[] _expectedBytes = [];

    [Given("er is een gerenderd beeld met bestandsnaam {string}")]
    public async Task GivenErIsEenGerenderdBeeldMetBestandsnaam(string bestandsnaam)
    {
        _expectedBytes = state.Faker.Random.Bytes(64);
        await app.Images.SaveAsync($"{bestandsnaam}.png", _expectedBytes, CancellationToken.None);
    }

    [When("het device het beeld ophaalt via {string}")]
    public async Task WhenHetDeviceHetBeeldOphaaltVia(string pad) =>
        state.Response = await api.Client.GetAsync(pad);

    [Then("is het antwoord een PNG met de bytes van het beeld")]
    public async Task ThenIsHetAntwoordEenPngMetDeBytesVanHetBeeld()
    {
        var bytes = await state.Response!.Content.ReadAsByteArrayAsync();

        await Assert.That(state.Response.Content.Headers.ContentType?.MediaType).IsEqualTo("image/png");
        await Assert.That(bytes.SequenceEqual(_expectedBytes)).IsTrue();
    }
}
