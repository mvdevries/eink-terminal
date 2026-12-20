using System.Net.Http.Json;
using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Api.IntegrationTests.Support;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Auth;

[Binding]
public sealed class AuthSteps(EinkTerminalApi api, ApiClient client, ScenarioState state)
{
    [Given("er bestaat nog geen eigenaar")]
    public Task GivenGeenEigenaar() => Task.CompletedTask;

    [Given("de eigenaar {string} bestaat met wachtwoord {string}")]
    public async Task GivenEigenaarBestaat(string username, string password)
    {
        var hasher = api.Services.GetRequiredService<IPasswordHasher>();
        await api.Database.PersistAsync(User.Create(username, username, hasher.Hash(password)));
    }

    [When("ik de installatie voltooi met gebruikersnaam {string} en wachtwoord {string}")]
    public async Task WhenInstallatie(string username, string password) =>
        state.Response = await client.Client.PostAsJsonAsync("/mgmt/auth/setup", new { username, password });

    [When("ik inlog met gebruikersnaam {string} en wachtwoord {string}")]
    public async Task WhenInloggen(string username, string password) =>
        state.Response = await client.Client.PostAsJsonAsync("/mgmt/auth/login", new { username, password });

    [Then("ben ik ingelogd als {string}")]
    public async Task ThenIngelogdAls(string username)
    {
        using var response = await client.Client.GetAsync("/mgmt/auth/status");
        var status = await response.Content.ReadFromJsonAsync<JsonElement>();

        await Assert.That(status.GetProperty("authenticated").GetBoolean()).IsTrue();
        await Assert.That(status.GetProperty("username").GetString()).IsEqualTo(username);
    }
}
