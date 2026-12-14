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
    [DisplayName("given an update with the same view key when syncing then the view keeps its id and takes the new details")]
    public async Task GivenAnUpdateWithTheSameViewKeyWhenSyncingThenTheViewKeepsItsIdAndTakesTheNewDetails()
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
    [DisplayName("given an update with a new view key when syncing then the view is added")]
    public async Task GivenAnUpdateWithANewViewKeyWhenSyncingThenTheViewIsAdded()
    {
        var app = NewApp("full");

        app.SyncViews([View.Create("full", "full", default, "full.html"), View.Create("half", "half", default, "half.html")]);

        await Assert.That(app.Views.Select(view => view.Key).ToList()).IsEquivalentTo(["full", "half"]);
    }

    [Test]
    [DisplayName("given an update without an old view key when syncing then that view is removed")]
    public async Task GivenAnUpdateWithoutAnOldViewKeyWhenSyncingThenThatViewIsRemoved()
    {
        var app = NewApp("full", "half");
        var keptId = app.Views.Single(view => view.Key == "full").Id;

        app.SyncViews([View.Create("full", "full", default, "full.html")]);

        await Assert.That(app.Views.Select(view => view.Id).ToList()).IsEquivalentTo([keptId]);
    }
}
