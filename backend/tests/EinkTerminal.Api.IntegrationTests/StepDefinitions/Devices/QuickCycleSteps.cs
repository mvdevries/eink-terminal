using System.Net.Http.Json;
using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Api.IntegrationTests.Support;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Testing;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Devices;

[Binding]
public sealed class QuickCycleSteps(
    ApiClient api,
    ScenarioState state,
    DeviceScenario device,
    QuickCycleScenario cycle,
    EinkTerminalApi app,
    TestDatabase database)
{
    private const string FriendlyIdCharacters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    [Given("a claimed device with {int} screens to choose from")]
    public async Task GivenAClaimedDeviceWithScreensToChooseFrom(int count)
    {
        var claimed = ProvisionClaimedDevice();
        var apps = Enumerable.Range(1, count).Select(NewApp).ToList();
        await database.PersistAsync([claimed, .. apps]);

        cycle.ViewIds.AddRange(apps.Select(candidate => candidate.Views[0].Id.Value));
        cycle.Slugs.AddRange(apps.Select(candidate => candidate.Slug));
    }

    [Given("the cycle of the device is on with a timeout of {int} seconds")]
    public async Task GivenTheCycleOfTheDeviceIsOnWithATimeoutOf(int seconds)
    {
        var quickCycle = QuickCycle.Create(new DeviceId(device.DeviceId!.Value));
        var configured = quickCycle.Configure(true, cycle.ViewIds.Select(id => new ViewId(id)).ToList(), seconds);
        await database.PersistAsync(quickCycle);

        await Assert.That(configured.IsSuccess).IsTrue();
    }

    [When("the owner presses the button of the device")]
    public async Task WhenTheOwnerPressesTheButtonOfTheDevice() =>
        await FetchDisplayAsync("EXT1");

    [When("the device wakes up on its timer")]
    public async Task WhenTheDeviceWakesUpOnItsTimer() =>
        await FetchDisplayAsync("timer");

    [When("{int} seconds pass")]
    public void WhenSecondsPass(int seconds) =>
        app.Clock.Advance(TimeSpan.FromSeconds(seconds));

    [Then("the device shows screen {int} of the cycle")]
    public async Task ThenTheDeviceShowsScreenOfTheCycle(int number)
    {
        using var json = await ReadJsonAsync();
        var filename = json.RootElement.GetProperty("filename").GetString();
        var imageUrl = json.RootElement.GetProperty("image_url").GetString();

        await Assert.That(filename).StartsWith($"{cycle.Slugs[number - 1]}-");
        await Assert.That(imageUrl).EndsWith($"/api/images/{filename}");
    }

    [Then("the device asks for a new screen after {int} seconds")]
    public async Task ThenTheDeviceAsksForANewScreenAfter(int seconds)
    {
        using var json = await ReadJsonAsync();

        await Assert.That(json.RootElement.GetProperty("refresh_rate").GetInt32()).IsEqualTo(seconds);
    }

    [When("I set the cycle of the device to all screens with timeout {int}")]
    public async Task WhenISetTheCycleOfTheDeviceToAllScreensWithTimeout(int seconds) =>
        state.Response = await api.Client.PutAsJsonAsync(QuickCyclePath(), new
        {
            enabled = true,
            viewIds = cycle.ViewIds,
            timeoutSeconds = seconds,
        });

    [When("I request the cycle of the device")]
    public async Task WhenIRequestTheCycleOfTheDevice() =>
        state.Response = await api.Client.GetAsync(QuickCyclePath());

    [Then("the cycle is on with all screens and a timeout of {int} seconds")]
    public async Task ThenTheCycleIsOnWithAllScreensAndATimeoutOf(int seconds)
    {
        using var json = await ReadJsonAsync();
        var viewIds = json.RootElement.GetProperty("viewIds").EnumerateArray().Select(value => value.GetGuid()).ToList();

        await Assert.That(json.RootElement.GetProperty("enabled").GetBoolean()).IsTrue();
        await Assert.That(viewIds.SequenceEqual(cycle.ViewIds)).IsTrue();
        await Assert.That(json.RootElement.GetProperty("timeoutSeconds").GetInt32()).IsEqualTo(seconds);
    }

    private Device ProvisionClaimedDevice()
    {
        device.MacAddress = state.Faker.Internet.Mac().ToUpperInvariant();
        device.ApiKey = state.Faker.Random.AlphaNumeric(32);
        device.FriendlyId = state.Faker.Random.String2(6, FriendlyIdCharacters);

        var protectedToken = new PassthroughSecretProtector().Protect(device.ApiKey);
        var provisioned = Device.Provision(device.MacAddress, Device.DefaultModel, protectedToken, device.FriendlyId, app.Clock.GetUtcNow()).Value;
        provisioned.Claim(state.Faker.Commerce.Department());
        device.DeviceId = provisioned.Id.Value;
        return provisioned;
    }

    private static App NewApp(int number)
    {
        var slug = $"cycle-{number}";
        var source = new AppSource(SourceType.Zip, $"{slug}.zip", DateTimeOffset.UnixEpoch);
        var created = App.CreateOk(slug, $"Cycle {number}", "1.0.0", $"/apps/{slug}", JsonDocument.Parse("{}"), source);
        created.ReplaceViews([View.Create("main", $"Cycle {number}", Template.Full, "index.html")]);
        return created;
    }

    private async Task FetchDisplayAsync(string updateSource)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/display");
        request.Headers.Add("ID", device.MacAddress);
        request.Headers.Add("Access-Token", device.ApiKey);
        request.Headers.Add("Update-Source", updateSource);

        state.Response = await api.Client.SendAsync(request);
    }

    private string QuickCyclePath() => $"/mgmt/devices/{device.DeviceId}/quick-cycle";

    private async Task<JsonDocument> ReadJsonAsync() => JsonDocument.Parse(await state.BodyAsync());
}
