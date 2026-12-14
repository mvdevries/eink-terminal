using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Infrastructure.Rendering;

namespace EinkTerminal.Api.IntegrationTests.Rendering;

[ClassDataSource<SharedDatabase>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(EfRenderRepositoryAppFilterTests))]
public sealed class EfRenderRepositoryAppFilterTests(SharedDatabase shared)
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    private App _wantedApp = null!;
    private List<Render> _wantedRenders = [];

    private TestDatabase Database => shared.Database;

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public async Task ResetAndSeedAsync()
    {
        await Database.ResetAsync();
        _wantedApp = NewApp("wanted", "full", "half");
        var otherApp = NewApp("other", "full");
        var expires = DateTimeOffset.UtcNow.AddDays(1);

        _wantedRenders =
        [
            Render.Succeeded(_wantedApp.Views[0].Id, null, 800, 480, "a.png", "h1", "a", 1, expires),
            Render.Succeeded(_wantedApp.Views[1].Id, null, 800, 480, "b.png", "h2", "b", 1, expires),
            Render.Failed(_wantedApp.Views[0].Id, null, 800, 480, "boom", 1, expires),
        ];
        var otherRenders = new List<Render>
        {
            Render.Succeeded(otherApp.Views[0].Id, null, 800, 480, "c.png", "h3", "c", 1, expires),
            Render.Succeeded(null, null, 800, 480, "d.png", "h4", "d", 1, expires),
        };

        await Database.PersistAsync(_wantedApp, otherApp);
        await Database.PersistAsync([.. _wantedRenders, .. otherRenders]);
    }

    [Test]
    [DisplayName("given renders of two apps when listing with app filter then only that app is returned")]
    public async Task GivenRendersOfTwoAppsWhenListingWithAppFilterThenOnlyThatAppIsReturned()
    {
        var page = await ListAsync(null, _wantedApp.Id);

        await Assert.That(page.Select(render => render.Id).ToHashSet()).IsEquivalentTo(_wantedRenders.Select(render => render.Id).ToHashSet());
    }

    [Test]
    [DisplayName("given renders of two apps when listing with app and status filter then both apply")]
    public async Task GivenRendersOfTwoAppsWhenListingWithAppAndStatusFilterThenBothApply()
    {
        var page = await ListAsync(RenderStatus.Failed, _wantedApp.Id);

        await Assert.That(page.Count).IsEqualTo(1);
        await Assert.That(page[0].Status).IsEqualTo(RenderStatus.Failed);
    }

    [Test]
    [DisplayName("given an unknown app when listing with app filter then nothing is returned")]
    public async Task GivenAnUnknownAppWhenListingWithAppFilterThenNothingIsReturned()
    {
        var page = await ListAsync(null, AppId.New());

        await Assert.That(page.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given renders of two apps when listing without app filter then all are returned")]
    public async Task GivenRendersOfTwoAppsWhenListingWithoutAppFilterThenAllAreReturned()
    {
        var page = await ListAsync(null, null);

        await Assert.That(page.Count).IsEqualTo(_wantedRenders.Count + 2);
    }

    private async Task<IReadOnlyList<Render>> ListAsync(RenderStatus? status, AppId? appId)
    {
        await using var context = Database.CreateContext();
        var repository = new EfRenderRepository(context);
        return await repository.ListPageAsync(status, appId, null, 50, CancellationToken.None);
    }

    private static App NewApp(string slug, params string[] viewKeys)
    {
        var app = App.CreateOk(slug, slug, "1.0.0", $"/apps/{slug}", JsonDocument.Parse("{}"), Source);
        app.ReplaceViews(viewKeys.Select(key => View.Create(key, key, default, $"{key}.html")));
        return app;
    }
}
