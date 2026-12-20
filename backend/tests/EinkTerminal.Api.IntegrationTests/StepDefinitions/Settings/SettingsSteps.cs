using System.Net.Http.Json;
using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Api.IntegrationTests.Support;
using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Domain.Platform;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Settings;

[Binding]
public sealed class SettingsSteps(EinkTerminalApi api, ApiClient client, ScenarioState state)
{
    [Given("the default settings are seeded")]
    public async Task GivenTheDefaultSettingsAreSeeded()
    {
        await using var scope = api.Services.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<SystemSettingsSeeder>();
        await seeder.SeedDefaultsAsync();
    }

    [Given("I am signed in as owner {string} with password {string}")]
    public async Task GivenIAmSignedInAsOwner(string username, string password)
    {
        using var response = await client.Client.PostAsJsonAsync("/mgmt/auth/setup", new { username, password });
        await Assert.That((int)response.StatusCode).IsEqualTo(204);
    }

    [When("I request the settings")]
    public async Task WhenIRequestTheSettings() =>
        state.Response = await client.Client.GetAsync("/mgmt/settings");

    [When("I update the settings to refresh {int} to {int}, retention {int} hour(s) and display language {string}")]
    public async Task WhenIUpdateTheSettings(int refreshMin, int refreshMax, int retentionHours, string displayLanguage) =>
        state.Response = await client.Client.PutAsJsonAsync("/mgmt/settings", new
        {
            refreshMinSeconds = refreshMin,
            refreshMaxSeconds = refreshMax,
            retentionHours,
            sleepScreenViewId = (Guid?)null,
            nothingScheduledScreenViewId = (Guid?)null,
            displayLanguage,
        });

    [Then("the response shows the default settings")]
    public async Task ThenTheResponseShowsTheDefaultSettings() =>
        await AssertSettingsAsync(
            SystemSettings.DefaultRefreshMinSeconds,
            SystemSettings.DefaultRefreshMaxSeconds,
            SystemSettings.DefaultRetentionHours,
            EinkTerminalApi.ServerTimeZoneId,
            DisplayLanguages.Default);

    [Then("the response shows refresh {int} to {int}, retention {int} hour(s), display language {string} and the time zone of the server")]
    public async Task ThenTheResponseShowsTheSettings(int refreshMin, int refreshMax, int retentionHours, string displayLanguage) =>
        await AssertSettingsAsync(refreshMin, refreshMax, retentionHours, EinkTerminalApi.ServerTimeZoneId, displayLanguage);

    private async Task AssertSettingsAsync(int refreshMin, int refreshMax, int retentionHours, string timeZone, string displayLanguage)
    {
        var body = await state.Response!.Content.ReadFromJsonAsync<JsonElement>();

        await Assert.That(body.GetProperty("refreshMinSeconds").GetInt32()).IsEqualTo(refreshMin);
        await Assert.That(body.GetProperty("refreshMaxSeconds").GetInt32()).IsEqualTo(refreshMax);
        await Assert.That(body.GetProperty("retentionHours").GetInt32()).IsEqualTo(retentionHours);
        await Assert.That(body.GetProperty("timeZone").GetString()).IsEqualTo(timeZone);
        await Assert.That(body.GetProperty("displayLanguage").GetString()).IsEqualTo(displayLanguage);
        await Assert.That(body.GetProperty("sleepScreenViewId").ValueKind).IsEqualTo(JsonValueKind.Null);
        await Assert.That(body.GetProperty("nothingScheduledScreenViewId").ValueKind).IsEqualTo(JsonValueKind.Null);
    }
}
