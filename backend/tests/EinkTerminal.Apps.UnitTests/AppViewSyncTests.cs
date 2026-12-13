using System.Text.Json;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppViewSyncTests
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    private static App NewApp(params string[] viewKeys)
    {
        var app = App.CreateOk("sample", "Sample", "1.0.0", "/apps/sample", JsonDocument.Parse("{}"), Source);
        app.ReplaceViews(viewKeys.Select(key => View.Create(key, key, default, $"{key}.html")));
        return app;
    }

    [Test]
    public async Task given_an_update_with_the_same_view_key_when_syncing_then_the_view_keeps_its_id_and_takes_the_new_details()
    {
        var app = NewApp("full");
        var originalId = app.Views[0].Id;

        app.SyncViews([View.Create("full", "Renamed", Template.Half, "views/new.html")]);

        await Assert.That(app.Views.Count).IsEqualTo(1);
        await Assert.That(app.Views[0].Id).IsEqualTo(originalId);
        await Assert.That(app.Views[0].Name).IsEqualTo("Renamed");
        await Assert.That(app.Views[0].Entry).IsEqualTo("views/new.html");
    }

    [Test]
    public async Task given_an_update_with_a_new_view_key_when_syncing_then_the_view_is_added()
    {
        var app = NewApp("full");

        app.SyncViews([View.Create("full", "full", default, "full.html"), View.Create("half", "half", default, "half.html")]);

        await Assert.That(app.Views.Select(view => view.Key).ToList()).IsEquivalentTo(["full", "half"]);
    }

    [Test]
    public async Task given_an_update_without_an_old_view_key_when_syncing_then_that_view_is_removed()
    {
        var app = NewApp("full", "half");
        var keptId = app.Views.Single(view => view.Key == "full").Id;

        app.SyncViews([View.Create("full", "full", default, "full.html")]);

        await Assert.That(app.Views.Select(view => view.Id).ToList()).IsEquivalentTo([keptId]);
    }
}
