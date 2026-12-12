using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Infrastructure.Rendering;

namespace EinkTerminal.Api.IntegrationTests.Rendering;

public sealed class EfRenderRepositoryAppFilterTests
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    [Test]
    public async Task Given_renders_of_two_apps_when_listing_with_app_filter_then_only_that_app_is_returned()
    {
        await using var scenario = await Scenario.CreateAsync();

        var page = await scenario.ListAsync(null, scenario.WantedApp.Id);

        await Assert.That(page.Select(render => render.Id).ToHashSet()).IsEquivalentTo(scenario.WantedRenders.Select(render => render.Id).ToHashSet());
    }

    [Test]
    public async Task Given_renders_of_two_apps_when_listing_with_app_and_status_filter_then_both_apply()
    {
        await using var scenario = await Scenario.CreateAsync();

        var page = await scenario.ListAsync(RenderStatus.Failed, scenario.WantedApp.Id);

        await Assert.That(page.Count).IsEqualTo(1);
        await Assert.That(page[0].Status).IsEqualTo(RenderStatus.Failed);
    }

    [Test]
    public async Task Given_an_unknown_app_when_listing_with_app_filter_then_nothing_is_returned()
    {
        await using var scenario = await Scenario.CreateAsync();

        var page = await scenario.ListAsync(null, AppId.New());

        await Assert.That(page.Count).IsEqualTo(0);
    }

    [Test]
    public async Task Given_renders_of_two_apps_when_listing_without_app_filter_then_all_are_returned()
    {
        await using var scenario = await Scenario.CreateAsync();

        var page = await scenario.ListAsync(null, null);

        await Assert.That(page.Count).IsEqualTo(scenario.WantedRenders.Count + 2);
    }

    private sealed class Scenario : IAsyncDisposable
    {
        private Scenario(TestDatabase database, App wantedApp, List<Render> wantedRenders)
        {
            Database = database;
            WantedApp = wantedApp;
            WantedRenders = wantedRenders;
        }

        public TestDatabase Database { get; }

        public App WantedApp { get; }

        public List<Render> WantedRenders { get; }

        public static async Task<Scenario> CreateAsync()
        {
            var postgres = await SharedTestContainers.Postgres.Value;
            var database = await TestDatabase.CreateAsync(postgres.GetConnectionString());
            var wantedApp = NewApp("wanted", "full", "half");
            var otherApp = NewApp("other", "full");
            var expires = DateTimeOffset.UtcNow.AddDays(1);

            var wantedRenders = new List<Render>
            {
                Render.Succeeded(wantedApp.Views[0].Id, null, 800, 480, "a.png", "h1", "a", 1, expires),
                Render.Succeeded(wantedApp.Views[1].Id, null, 800, 480, "b.png", "h2", "b", 1, expires),
                Render.Failed(wantedApp.Views[0].Id, null, 800, 480, "boom", 1, expires),
            };
            var otherRenders = new List<Render>
            {
                Render.Succeeded(otherApp.Views[0].Id, null, 800, 480, "c.png", "h3", "c", 1, expires),
                Render.Succeeded(null, null, 800, 480, "d.png", "h4", "d", 1, expires),
            };

            await database.PersistAsync(wantedApp, otherApp);
            await database.PersistAsync([.. wantedRenders, .. otherRenders]);
            return new Scenario(database, wantedApp, wantedRenders);
        }

        public async Task<IReadOnlyList<Render>> ListAsync(RenderStatus? status, AppId? appId)
        {
            await using var context = Database.CreateContext();
            var repository = new EfRenderRepository(context);
            return await repository.ListPageAsync(status, appId, null, 50, CancellationToken.None);
        }

        public async ValueTask DisposeAsync() => await Database.DropAsync();

        private static App NewApp(string slug, params string[] viewKeys)
        {
            var app = App.CreateOk(slug, slug, "1.0.0", $"/apps/{slug}", JsonDocument.Parse("{}"), Source);
            app.ReplaceViews(viewKeys.Select(key => View.Create(key, key, default, $"{key}.html")));
            return app;
        }
    }
}
