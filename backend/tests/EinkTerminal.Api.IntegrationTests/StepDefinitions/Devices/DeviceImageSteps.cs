using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Api.IntegrationTests.Support;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Devices;

[Binding]
public sealed class DeviceImageSteps(ApiClient api, ScenarioState state, EinkTerminalApi app)
{
    private byte[] _expectedBytes = [];

    [Given("there is a rendered image with file name {string}")]
    public async Task GivenThereIsARenderedImageWithFileName(string fileName)
    {
        _expectedBytes = state.Faker.Random.Bytes(64);
        await app.Images.SaveAsync($"{fileName}.png", _expectedBytes, CancellationToken.None);
    }

    [When("the device fetches the image through {string}")]
    public async Task WhenTheDeviceFetchesTheImageThrough(string path) =>
        state.Response = await api.Client.GetAsync(path);

    [Then("the response is a PNG with the bytes of the image")]
    public async Task ThenTheResponseIsAPngWithTheBytesOfTheImage()
    {
        var bytes = await state.Response!.Content.ReadAsByteArrayAsync();

        await Assert.That(state.Response.Content.Headers.ContentType?.MediaType).IsEqualTo("image/png");
        await Assert.That(bytes.SequenceEqual(_expectedBytes)).IsTrue();
    }
}
