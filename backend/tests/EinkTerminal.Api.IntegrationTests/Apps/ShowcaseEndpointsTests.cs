using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.QuickCycles;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Api.IntegrationTests.Apps;

[ClassDataSource<QuickCycleApi>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(ShowcaseEndpointsTests))]
public sealed class ShowcaseEndpointsTests(QuickCycleApi api)
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public Task ResetAsync() => api.ResetAsync();

    [Test]
    [DisplayName("given an app with a preview when a visitor who is not signed in asks for the showcase then the preview is listed and served")]
    public async Task GivenAnAppWithAPreviewWhenAVisitorWhoIsNotSignedInAsksForTheShowcaseThenThePreviewIsListedAndServed()
    {
        var app = await SeedAppWithPreviewAsync();
        using var client = api.CreateClient();

        var items = await client.GetFromJsonAsync<JsonElement[]>("/mgmt/showcase");
        using var image = await client.GetAsync($"/mgmt/showcase/{app.Id.Value}/{app.Views[0].Id.Value}");

        await Assert.That(items!.Length).IsEqualTo(1);
        await Assert.That(items[0].GetProperty("viewId").GetGuid()).IsEqualTo(app.Views[0].Id.Value);
        await Assert.That(image.StatusCode).IsEqualTo(HttpStatusCode.OK);
    }

    [Test]
    [DisplayName("given a view that is not in the showcase when a visitor asks for its image then it is not found")]
    public async Task GivenAViewThatIsNotInTheShowcaseWhenAVisitorAsksForItsImageThenItIsNotFound()
    {
        var app = await SeedAppWithPreviewAsync();
        using var client = api.CreateClient();

        using var image = await client.GetAsync($"/mgmt/showcase/{app.Id.Value}/{ViewId.New().Value}");

        await Assert.That(image.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
    }

    private async Task<App> SeedAppWithPreviewAsync()
    {
        var manifest = JsonDocument.Parse("""{ "views": [ { "key": "today", "preview": "preview.png" } ] }""");
        var app = App.CreateOk("weather", "Weather", "1.0.0", "/apps/weather", manifest, Source);
        app.ReplaceViews([View.Create("today", "Today", Template.Full, "today.html")]);
        api.WriteAppFile("weather", "preview.png", "png");
        await api.Database.PersistAsync(app);
        return app;
    }
}
