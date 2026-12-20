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
    [Given("no owner exists yet")]
    public Task GivenNoOwnerExistsYet() => Task.CompletedTask;

    [Given("the owner {string} exists with password {string}")]
    public async Task GivenTheOwnerExists(string username, string password)
    {
        var hasher = api.Services.GetRequiredService<IPasswordHasher>();
        await api.Database.PersistAsync(User.Create(username, username, hasher.Hash(password)));
    }

    [When("I complete the setup with username {string} and password {string}")]
    public async Task WhenICompleteTheSetup(string username, string password) =>
        state.Response = await client.Client.PostAsJsonAsync("/mgmt/auth/setup", new { username, password });

    [When("I sign in with username {string} and password {string}")]
    public async Task WhenISignIn(string username, string password) =>
        state.Response = await client.Client.PostAsJsonAsync("/mgmt/auth/login", new { username, password });

    [Then("I am signed in as {string}")]
    public async Task ThenIAmSignedInAs(string username)
    {
        using var response = await client.Client.GetAsync("/mgmt/auth/status");
        var status = await response.Content.ReadFromJsonAsync<JsonElement>();

        await Assert.That(status.GetProperty("authenticated").GetBoolean()).IsTrue();
        await Assert.That(status.GetProperty("username").GetString()).IsEqualTo(username);
    }
}
