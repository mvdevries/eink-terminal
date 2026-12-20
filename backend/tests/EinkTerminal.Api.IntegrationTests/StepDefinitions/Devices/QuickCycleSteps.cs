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

    [Given("een geclaimd device met {int} schermen om uit te kiezen")]
    public async Task GivenEenGeclaimdDeviceMetSchermenOmUitTeKiezen(int aantal)
    {
        var claimed = ProvisionClaimedDevice();
        var apps = Enumerable.Range(1, aantal).Select(NewApp).ToList();
        await database.PersistAsync([claimed, .. apps]);

        cycle.ViewIds.AddRange(apps.Select(candidate => candidate.Views[0].Id.Value));
        cycle.Slugs.AddRange(apps.Select(candidate => candidate.Slug));
    }

    [Given("de cyclus van het device staat aan met een timeout van {int} seconden")]
    public async Task GivenDeCyclusVanHetDeviceStaatAanMetEenTimeoutVan(int seconden)
    {
        var quickCycle = QuickCycle.Create(new DeviceId(device.DeviceId!.Value));
        var configured = quickCycle.Configure(true, cycle.ViewIds.Select(id => new ViewId(id)).ToList(), seconden);
        await database.PersistAsync(quickCycle);

        await Assert.That(configured.IsSuccess).IsTrue();
    }

    [When("de eigenaar op de knop van het device drukt")]
    public async Task WhenDeEigenaarOpDeKnopVanHetDeviceDrukt() =>
        await FetchDisplayAsync("EXT1");

    [When("het device op de timer wakker wordt")]
    public async Task WhenHetDeviceOpDeTimerWakkerWordt() =>
        await FetchDisplayAsync("timer");

    [When("er {int} seconden verstrijken")]
    public void WhenErSecondenVerstrijken(int seconden) =>
        app.Clock.Advance(TimeSpan.FromSeconds(seconden));

    [Then("toont het device scherm {int} van de cyclus")]
    public async Task ThenToontHetDeviceSchermVanDeCyclus(int nummer)
    {
        using var json = await ReadJsonAsync();
        var filename = json.RootElement.GetProperty("filename").GetString();
        var imageUrl = json.RootElement.GetProperty("image_url").GetString();

        await Assert.That(filename).StartsWith($"{cycle.Slugs[nummer - 1]}-");
        await Assert.That(imageUrl).EndsWith($"/api/images/{filename}");
    }

    [Then("vraagt het device na {int} seconden een nieuw scherm")]
    public async Task ThenVraagtHetDeviceNaSecondenEenNieuwScherm(int seconden)
    {
        using var json = await ReadJsonAsync();

        await Assert.That(json.RootElement.GetProperty("refresh_rate").GetInt32()).IsEqualTo(seconden);
    }

    [When("ik de cyclus van het device instel op alle schermen met timeout {int}")]
    public async Task WhenIkDeCyclusVanHetDeviceInstelOpAlleSchermenMetTimeout(int seconden) =>
        state.Response = await api.Client.PutAsJsonAsync(QuickCyclePath(), new
        {
            enabled = true,
            viewIds = cycle.ViewIds,
            timeoutSeconds = seconden,
        });

    [When("ik de cyclus van het device opvraag")]
    public async Task WhenIkDeCyclusVanHetDeviceOpvraag() =>
        state.Response = await api.Client.GetAsync(QuickCyclePath());

    [Then("staat de cyclus aan met alle schermen en een timeout van {int} seconden")]
    public async Task ThenStaatDeCyclusAanMetAlleSchermenEnEenTimeoutVan(int seconden)
    {
        using var json = await ReadJsonAsync();
        var viewIds = json.RootElement.GetProperty("viewIds").EnumerateArray().Select(value => value.GetGuid()).ToList();

        await Assert.That(json.RootElement.GetProperty("enabled").GetBoolean()).IsTrue();
        await Assert.That(viewIds.SequenceEqual(cycle.ViewIds)).IsTrue();
        await Assert.That(json.RootElement.GetProperty("timeoutSeconds").GetInt32()).IsEqualTo(seconden);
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
