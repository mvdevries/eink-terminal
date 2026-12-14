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
    [Given("de standaardinstellingen zijn geseed")]
    public async Task GivenDeStandaardinstellingenZijnGeseed()
    {
        await using var scope = api.Services.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<SystemSettingsSeeder>();
        await seeder.SeedDefaultsAsync();
    }

    [Given("ik ben ingelogd als eigenaar {string} met wachtwoord {string}")]
    public async Task GivenIkBenIngelogdAlsEigenaar(string username, string password)
    {
        using var response = await client.Client.PostAsJsonAsync("/mgmt/auth/setup", new { username, password });
        await Assert.That((int)response.StatusCode).IsEqualTo(204);
    }

    [When("ik de instellingen opvraag")]
    public async Task WhenIkDeInstellingenOpvraag() =>
        state.Response = await client.Client.GetAsync("/mgmt/settings");

    [When("ik de instellingen bijwerk naar verversing {int} tot {int}, bewaartermijn {int} uur en tijdzone {string}")]
    public async Task WhenIkDeInstellingenBijwerk(int refreshMin, int refreshMax, int retentionHours, string timeZone) =>
        state.Response = await client.Client.PutAsJsonAsync("/mgmt/settings", new
        {
            refreshMinSeconds = refreshMin,
            refreshMaxSeconds = refreshMax,
            retentionHours,
            timeZone,
            sleepScreenViewId = (Guid?)null,
            nothingScheduledScreenViewId = (Guid?)null,
        });

    [Then("toont het antwoord de standaardinstellingen")]
    public async Task ThenToontHetAntwoordDeStandaardinstellingen() =>
        await AssertSettingsAsync(
            SystemSettings.DefaultRefreshMinSeconds,
            SystemSettings.DefaultRefreshMaxSeconds,
            SystemSettings.DefaultRetentionHours,
            SystemSettings.DefaultTimeZone);

    [Then("toont het antwoord verversing {int} tot {int}, bewaartermijn {int} uur en tijdzone {string}")]
    public async Task ThenToontHetAntwoordDeInstellingen(int refreshMin, int refreshMax, int retentionHours, string timeZone) =>
        await AssertSettingsAsync(refreshMin, refreshMax, retentionHours, timeZone);

    private async Task AssertSettingsAsync(int refreshMin, int refreshMax, int retentionHours, string timeZone)
    {
        var body = await state.Response!.Content.ReadFromJsonAsync<JsonElement>();

        await Assert.That(body.GetProperty("refreshMinSeconds").GetInt32()).IsEqualTo(refreshMin);
        await Assert.That(body.GetProperty("refreshMaxSeconds").GetInt32()).IsEqualTo(refreshMax);
        await Assert.That(body.GetProperty("retentionHours").GetInt32()).IsEqualTo(retentionHours);
        await Assert.That(body.GetProperty("timeZone").GetString()).IsEqualTo(timeZone);
        await Assert.That(body.GetProperty("sleepScreenViewId").ValueKind).IsEqualTo(JsonValueKind.Null);
        await Assert.That(body.GetProperty("nothingScheduledScreenViewId").ValueKind).IsEqualTo(JsonValueKind.Null);
    }
}
