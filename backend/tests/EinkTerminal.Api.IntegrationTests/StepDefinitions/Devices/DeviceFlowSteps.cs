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
    [Given("een nieuw device met een onbekend MAC-adres")]
    public void GivenEenNieuwDeviceMetEenOnbekendMacAdres() =>
        scenario.MacAddress = state.Faker.Internet.Mac().ToUpperInvariant();

    [When("het device zich meldt via {string}")]
    public async Task WhenHetDeviceZichMeldtVia(string pad)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, pad);
        request.Headers.Add("ID", scenario.MacAddress);
        request.Headers.Add("FW-Version", "1.6.0");
        request.Headers.Add("Model", "og");

        state.Response = await api.Client.SendAsync(request);
    }

    [Then("heeft het device een api_key en een friendly_id gekregen")]
    public async Task ThenHeeftHetDeviceEenApiKeyEnEenFriendlyIdGekregen()
    {
        using var json = await ReadJsonAsync();
        scenario.ApiKey = json.RootElement.GetProperty("api_key").GetString()!;
        scenario.FriendlyId = json.RootElement.GetProperty("friendly_id").GetString()!;

        await Assert.That(scenario.ApiKey).IsNotEmpty();
        await Assert.That(scenario.FriendlyId).IsNotEmpty();
    }

    [When("het device het scherm ophaalt via {string}")]
    public async Task WhenHetDeviceHetSchermOphaaltVia(string pad) =>
        await FetchDisplayAsync(pad, "Access-Token");

    [When("het device het scherm ophaalt via {string} met underscore-headers")]
    public async Task WhenHetDeviceHetSchermOphaaltViaMetUnderscoreHeaders(string pad) =>
        await FetchDisplayAsync(pad, "Access_Token");

    [Then("toont het device de wacht-toestand")]
    public async Task ThenToontHetDeviceDeWachtToestand()
    {
        using var json = await ReadJsonAsync();
        var filename = json.RootElement.GetProperty("filename").GetString();
        var imageUrl = json.RootElement.GetProperty("image_url").GetString();

        await Assert.That(filename).StartsWith(FakeDeviceDisplayResolver.PendingPrefix);
        await Assert.That(filename).IsNotEmpty();
        await Assert.That(imageUrl).EndsWith($"/{filename}");
    }

    [When("de eigenaar het device claimt als {string}")]
    public async Task WhenDeEigenaarHetDeviceClaimtAls(string naam)
    {
        var stored = await database.QueryAsync(context =>
            context.Devices.SingleAsync(candidate => candidate.MacAddress == scenario.MacAddress));

        await using var scope = app.Services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<ManageDevices>().ClaimAsync(stored.Id.Value, naam, CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Then("heeft het device een leeg rooster")]
    public async Task ThenHeeftHetDeviceEenLeegRooster()
    {
        var stored = await database.QueryAsync(context =>
            context.Devices.SingleAsync(candidate => candidate.MacAddress == scenario.MacAddress));

        await using var scope = app.Services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<SchedulesHandler>().GetByDeviceAsync(stored.Id, CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Days.Count).IsEqualTo(0);
        await Assert.That(stored.ScheduleId).IsEqualTo(result.Value.Id);
    }

    [Then("toont het device zijn eigen scherm")]
    public async Task ThenToontHetDeviceZijnEigenScherm()
    {
        using var json = await ReadJsonAsync();
        var filename = json.RootElement.GetProperty("filename").GetString();
        var refreshRate = json.RootElement.GetProperty("refresh_rate").GetInt32();

        await Assert.That(filename).StartsWith(FakeDeviceDisplayResolver.ContentPrefix);
        await Assert.That(refreshRate).IsEqualTo(FakeDeviceDisplayResolver.RefreshRateSeconds);
    }

    private async Task FetchDisplayAsync(string pad, string tokenHeader)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, pad);
        request.Headers.Add("ID", scenario.MacAddress);
        request.Headers.Add(tokenHeader, scenario.ApiKey);

        state.Response = await api.Client.SendAsync(request);
    }

    private async Task<JsonDocument> ReadJsonAsync() => JsonDocument.Parse(await state.BodyAsync());
}
