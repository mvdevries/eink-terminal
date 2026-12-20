using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Platform;

[Binding]
public sealed class SystemSettingsSteps(EinkTerminalApi api, TestDatabase database)
{
    [Given("the default settings are seeded twice")]
    public async Task GivenTheDefaultSettingsAreSeededTwice()
    {
        await SeedOnceAsync();
        await SeedOnceAsync();
    }

    [Then("there is exactly {int} settings row")]
    public async Task ThenThereIsExactlyThisNumberOfSettingsRows(int count)
    {
        var actual = await database.QueryAsync(context => context.SystemSettings.CountAsync());

        await Assert.That(actual).IsEqualTo(count);
    }

    [Then("the settings have the default retention of {int} hour(s)")]
    public async Task ThenTheSettingsHaveTheDefaultRetention(int retentionHours)
    {
        var settings = await database.QueryAsync(context => context.SystemSettings.SingleAsync());

        await Assert.That(settings.RetentionHours).IsEqualTo(retentionHours);
        await Assert.That(settings.SleepScreenViewId).IsNull();
        await Assert.That(settings.NothingScheduledScreenViewId).IsNull();
    }

    private async Task SeedOnceAsync()
    {
        await using var scope = api.Services.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<SystemSettingsSeeder>();
        await seeder.SeedDefaultsAsync();
    }
}
