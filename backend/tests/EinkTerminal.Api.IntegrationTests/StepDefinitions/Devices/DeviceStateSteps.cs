using System.Net.Http.Json;
using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Api.IntegrationTests.Support;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Platform;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Devices;

[Binding]
public sealed class DeviceStateSteps(
    ApiClient api,
    ScenarioState state,
    DeviceScenario device,
    DeviceStateScenario states,
    EinkTerminalApi app,
    TestDatabase database)
{
    private const string FriendlyIdCharacters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    [Given("a claimed device without a schedule")]
    public async Task GivenAClaimedDeviceWithoutASchedule() =>
        await database.PersistAsync(ProvisionClaimedDevice());

    [Given("the settings use time zone {string}")]
    public async Task GivenTheSettingsUseTimeZone(string timeZone)
    {
        var settings = SystemSettings.Create(
            SystemSettings.DefaultRefreshMinSeconds,
            SystemSettings.DefaultRefreshMaxSeconds,
            SystemSettings.DefaultRetentionHours,
            timeZone).Value;
        await database.PersistAsync(settings);
    }

    [Given("an app with one view")]
    public async Task GivenAnAppWithOneView()
    {
        var slug = "stscreen";
        var source = new AppSource(SourceType.Zip, $"{slug}.zip", DateTimeOffset.UnixEpoch);
        var created = App.CreateOk(slug, "State screen", "1.0.0", $"/apps/{slug}", JsonDocument.Parse("{}"), source);
        created.ReplaceViews([View.Create("main", "State screen", Template.Full, "index.html")]);
        await database.PersistAsync(created);

        states.AppSlug = slug;
        states.ViewId = created.Views[0].Id;
    }

    [Given("a claimed device with a block from {string} to {string} later today")]
    public async Task GivenAClaimedDeviceWithABlockLaterToday(string start, string end)
    {
        var claimed = ProvisionClaimedDevice();
        var schedule = Schedule.Create(claimed.Id);
        var plan = DayPlan.Create(schedule.Id, "Today").Value;
        var block = plan.AddBlock(TimeOnly.Parse(start), TimeOnly.Parse(end), 900, Rotation.Sequence).Value;
        plan.AddSlide(block.Id, Layout.Full, [new SlideViewDefinition(ViewPosition.Full, states.ViewId!.Value, null)]);
        schedule.SetDays([new ScheduleDayAssignment(app.Clock.GetUtcNow().DayOfWeek, plan.Id)]);
        claimed.AttachSchedule(schedule.Id);

        await database.PersistAsync(claimed, schedule, plan);
    }

    [Given("the render worker is unavailable")]
    public void GivenTheRenderWorkerIsUnavailable() =>
        app.RenderClient.Fails = true;

    [When("the render worker is available again")]
    public void WhenTheRenderWorkerIsAvailableAgain() =>
        app.RenderClient.Fails = false;

    [When("the owner chooses the app view as the sleep screen")]
    public async Task WhenTheOwnerChoosesTheAppViewAsTheSleepScreen()
    {
        using var current = await api.Client.GetAsync("/mgmt/settings");
        var settings = await current.Content.ReadFromJsonAsync<JsonElement>();

        state.Response = await api.Client.PutAsJsonAsync("/mgmt/settings", new
        {
            refreshMinSeconds = settings.GetProperty("refreshMinSeconds").GetInt32(),
            refreshMaxSeconds = settings.GetProperty("refreshMaxSeconds").GetInt32(),
            retentionHours = settings.GetProperty("retentionHours").GetInt32(),
            timeZone = settings.GetProperty("timeZone").GetString(),
            sleepScreenViewId = states.ViewId!.Value.Value,
            nothingScheduledScreenViewId = (Guid?)null,
        });
    }

    [When("the planner runs")]
    public async Task WhenThePlannerRuns()
    {
        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<RenderPlanner>().RunOnceAsync(CancellationToken.None);
    }

    [When("the owner asks what the device shows")]
    public async Task WhenTheOwnerAsksWhatTheDeviceShows() =>
        state.Response = await api.Client.GetAsync($"/mgmt/devices/{device.DeviceId}/current");

    [Then("the device shows the nothing scheduled screen")]
    public async Task ThenTheDeviceShowsTheNothingScheduledScreen() =>
        await Assert.That(await FilenameAsync()).StartsWith("empty-");

    [Then("the device shows the sleeping screen")]
    public async Task ThenTheDeviceShowsTheSleepingScreen() =>
        await Assert.That(await FilenameAsync()).StartsWith("sleeping-");

    [Then("the device shows the render of the app view")]
    public async Task ThenTheDeviceShowsTheRenderOfTheAppView() =>
        await Assert.That(await FilenameAsync()).StartsWith($"{states.AppSlug}-");

    [Then("the device is reported as sleeping until {string}")]
    public async Task ThenTheDeviceIsReportedAsSleepingUntil(string moment)
    {
        using var json = JsonDocument.Parse(await state.BodyAsync());

        await Assert.That(json.RootElement.GetProperty("kind").GetString()).IsEqualTo("sleeping");
        await Assert.That(json.RootElement.GetProperty("sleepUntil").GetDateTimeOffset()).IsEqualTo(DateTimeOffset.Parse(moment));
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

    private async Task<string?> FilenameAsync()
    {
        using var json = JsonDocument.Parse(await state.BodyAsync());
        return json.RootElement.GetProperty("filename").GetString();
    }
}
