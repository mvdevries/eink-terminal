using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class ShowcaseSelectionTests
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    [Test]
    [DisplayName("given an app with a half and a full preview when choosing its showcase then the full view is used")]
    public async Task GivenAnAppWithAHalfAndAFullPreviewWhenChoosingItsShowcaseThenTheFullViewIsUsed()
    {
        var app = NewApp("weather", ("half", Template.Half, "half.png"), ("full", Template.Full, "full.png"));

        var item = GetShowcaseHandler.FirstPreviewOf(app, _ => true);

        await Assert.That(item!.Preview).IsEqualTo("full.png");
        await Assert.That(item.ViewId).IsEqualTo(app.Views.Single(view => view.Key == "full").Id.Value);
    }

    [Test]
    [DisplayName("given an app without previews when choosing its showcase then it is left out")]
    public async Task GivenAnAppWithoutPreviewsWhenChoosingItsShowcaseThenItIsLeftOut()
    {
        var app = NewApp("clock", ("full", Template.Full, null));

        var item = GetShowcaseHandler.FirstPreviewOf(app, _ => true);

        await Assert.That(item).IsNull();
    }

    [Test]
    [DisplayName("given more apps with previews than fit when selecting the showcase then at most five are returned")]
    public async Task GivenMoreAppsWithPreviewsThanFitWhenSelectingTheShowcaseThenAtMostFiveAreReturned()
    {
        var apps = Enumerable.Range(1, 7).Select(number => NewApp($"app{number}", ("full", Template.Full, "preview.png")));

        var showcase = GetShowcaseHandler.SelectShowcase(apps, _ => true);

        await Assert.That(showcase.Count).IsEqualTo(GetShowcaseHandler.MaxItems);
    }

    [Test]
    [DisplayName("given an app whose preview file is missing when choosing its showcase then it is left out")]
    public async Task GivenAnAppWhosePreviewFileIsMissingWhenChoosingItsShowcaseThenItIsLeftOut()
    {
        var app = NewApp("weather", ("full", Template.Full, "full.png"));

        var item = GetShowcaseHandler.FirstPreviewOf(app, _ => false);

        await Assert.That(item).IsNull();
    }

    private static App NewApp(string slug, params (string Key, Template Template, string? Preview)[] views)
    {
        var manifestViews = views.Select(view => view.Preview is null
            ? (object)new { key = view.Key }
            : new { key = view.Key, preview = view.Preview });
        var manifest = JsonDocument.Parse(JsonSerializer.Serialize(new { views = manifestViews }));
        var app = App.CreateOk(slug, slug, "1.0.0", $"/apps/{slug}", manifest, Source);
        app.ReplaceViews(views.Select(view => View.Create(view.Key, view.Key, view.Template, $"{view.Key}.html")));
        return app;
    }
}
