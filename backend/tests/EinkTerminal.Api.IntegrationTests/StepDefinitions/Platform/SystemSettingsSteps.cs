using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Platform;

[Binding]
public sealed class SystemSettingsSteps(EinkTerminalApi api, TestDatabase database)
{
    [Given("de standaardinstellingen worden tweemaal geseed")]
    public async Task GivenDeStandaardinstellingenWordenTweemaalGeseed()
    {
        await SeedOnceAsync();
        await SeedOnceAsync();
    }

    [Then("is er precies {int} instellingen-rij")]
    public async Task ThenIsErPreciesInstellingenRij(int count)
    {
        var actual = await database.QueryAsync(context => context.SystemSettings.CountAsync());

        await Assert.That(actual).IsEqualTo(count);
    }

    [Then("heeft de instelling de standaard idle-tekst {string}")]
    public async Task ThenHeeftDeInstellingDeStandaardIdleTekst(string idleMessage)
    {
        var settings = await database.QueryAsync(context => context.SystemSettings.SingleAsync());

        await Assert.That(settings.IdleMessage).IsEqualTo(idleMessage);
    }

    private async Task SeedOnceAsync()
    {
        await using var scope = api.Services.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<SystemSettingsSeeder>();
        await seeder.SeedDefaultsAsync();
    }
}
