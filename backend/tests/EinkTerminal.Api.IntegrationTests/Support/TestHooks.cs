using Bogus;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using Reqnroll.BoDi;

namespace EinkTerminal.Api.IntegrationTests.Support;

[Binding]
public sealed class TestHooks(FeatureContext featureContext, ScenarioContext scenarioContext, IObjectContainer container)
{
    [BeforeFeature]
    public static async Task BeforeFeatureAsync(FeatureContext featureContext)
    {
        EinkTerminalApi api = featureContext.FeatureInfo.Tags.Contains("real-display") ? new DeviceStatesApi() : new EinkTerminalApi();
        await api.InitializeAsync();
        featureContext.Set(api);
    }

    [AfterFeature]
    public static async Task AfterFeatureAsync(FeatureContext featureContext) =>
        await featureContext.Get<EinkTerminalApi>().DisposeAsync();

    [BeforeScenario]
    public async Task BeforeScenarioAsync()
    {
        var api = featureContext.Get<EinkTerminalApi>();
        await api.Database.ResetAsync();

        var faker = new Faker("nl") { Random = new Randomizer(Seed(featureContext.FeatureInfo.Title, scenarioContext.ScenarioInfo.Title)) };

        container.RegisterInstanceAs(api);
        container.RegisterInstanceAs(api.Database);
        container.RegisterInstanceAs(new ApiClient(api.CreateClient()));
        container.RegisterInstanceAs(new ScenarioState(faker));
    }

    private static int Seed(string feature, string scenario)
    {
        unchecked
        {
            var hash = (int)2166136261;
            foreach (var character in $"{feature}.{scenario}")
            {
                hash = (hash ^ character) * 16777619;
            }

            return hash;
        }
    }
}
