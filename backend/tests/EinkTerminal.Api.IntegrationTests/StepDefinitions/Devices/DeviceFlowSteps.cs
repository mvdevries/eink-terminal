using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Api.IntegrationTests.Support;
using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Application.Features.Scheduling;
using EinkTerminal.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Devices;

[Binding]
public sealed class DeviceFlowSteps(
    ApiClient api,
    ScenarioState state,
    DeviceScenario scenario,
    EinkTerminalApi app,
    TestDatabase database)
{
    [Given("a new device with an unknown MAC address")]
    public void GivenANewDeviceWithAnUnknownMacAddress() =>
        scenario.MacAddress = state.Faker.Internet.Mac().ToUpperInvariant();

    [When("the device signs up through {string}")]
    public async Task WhenTheDeviceSignsUpThrough(string path)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("ID", scenario.MacAddress);
        request.Headers.Add("FW-Version", "1.6.0");
        request.Headers.Add("Model", "og");

        state.Response = await api.Client.SendAsync(request);
    }

    [Then("the device has received an api_key and a friendly_id")]
    public async Task ThenTheDeviceHasReceivedAnApiKeyAndAFriendlyId()
    {
        using var json = await ReadJsonAsync();
        scenario.ApiKey = json.RootElement.GetProperty("api_key").GetString()!;
        scenario.FriendlyId = json.RootElement.GetProperty("friendly_id").GetString()!;

        await Assert.That(scenario.ApiKey).IsNotEmpty();
        await Assert.That(scenario.FriendlyId).IsNotEmpty();
    }

    [When("the device fetches its screen through {string}")]
    public async Task WhenTheDeviceFetchesItsScreenThrough(string path) =>
        await FetchDisplayAsync(path, "Access-Token");

    [When("the device fetches its screen through {string} with underscore headers")]
    public async Task WhenTheDeviceFetchesItsScreenThroughWithUnderscoreHeaders(string path) =>
        await FetchDisplayAsync(path, "Access_Token");

    [Then("the device shows the waiting state")]
    public async Task ThenTheDeviceShowsTheWaitingState()
    {
        using var json = await ReadJsonAsync();
        var filename = json.RootElement.GetProperty("filename").GetString();
        var imageUrl = json.RootElement.GetProperty("image_url").GetString();

        await Assert.That(filename).StartsWith(FakeDeviceDisplayResolver.PendingPrefix);
        await Assert.That(filename).IsNotEmpty();
        await Assert.That(imageUrl).EndsWith($"/{filename}");
    }

    [When("the owner claims the device as {string}")]
    public async Task WhenTheOwnerClaimsTheDeviceAs(string name)
    {
        var stored = await database.QueryAsync(context =>
            context.Devices.SingleAsync(candidate => candidate.MacAddress == scenario.MacAddress));

        await using var scope = app.Services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<ManageDevices>().ClaimAsync(stored.Id.Value, name, CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Then("the device has an empty planning")]
    public async Task ThenTheDeviceHasAnEmptyPlanning()
    {
        var stored = await database.QueryAsync(context =>
            context.Devices.SingleAsync(candidate => candidate.MacAddress == scenario.MacAddress));

        await using var scope = app.Services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<SchedulesHandler>().GetByDeviceAsync(stored.Id, CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Days.Count).IsEqualTo(0);
        await Assert.That(stored.ScheduleId).IsEqualTo(result.Value.Id);
    }

    [Then("the device shows its own screen")]
    public async Task ThenTheDeviceShowsItsOwnScreen()
    {
        using var json = await ReadJsonAsync();
        var filename = json.RootElement.GetProperty("filename").GetString();
        var refreshRate = json.RootElement.GetProperty("refresh_rate").GetInt32();

        await Assert.That(filename).StartsWith(FakeDeviceDisplayResolver.ContentPrefix);
        await Assert.That(refreshRate).IsEqualTo(FakeDeviceDisplayResolver.RefreshRateSeconds);
    }

    private async Task FetchDisplayAsync(string path, string tokenHeader)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("ID", scenario.MacAddress);
        request.Headers.Add(tokenHeader, scenario.ApiKey);

        state.Response = await api.Client.SendAsync(request);
    }

    private async Task<JsonDocument> ReadJsonAsync() => JsonDocument.Parse(await state.BodyAsync());
}
