using System.Net;

namespace EinkTerminal.Api.IntegrationTests.QuickCycles;

[ClassDataSource<QuickCycleApi>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(InternalViewEndpointTests))]
public sealed class InternalViewEndpointTests(QuickCycleApi api)
{
    private const string AppDocument = "<!DOCTYPE html><html><head><title>Cycle</title></head><body>cycle view</body></html>";

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public Task ResetAsync() => api.ResetAsync();

    [Test]
    [DisplayName("given an app view when requesting its render page then it frames the view with its view id")]
    public async Task GivenAnAppViewWhenRequestingItsRenderPageThenItFramesTheViewWithItsViewId()
    {
        var apps = await api.AddAppsAsync(1);
        var viewId = apps[0].Views[0].Id.Value;
        using var client = api.CreateClient();

        var html = await client.GetStringAsync($"/internal/render/views/{viewId}");

        await Assert.That(html.StartsWith("<!DOCTYPE html>", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains($"/internal/apps/cycle-1/index.html?view={viewId}", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given an unknown view when requesting its render page then it is not found")]
    public async Task GivenAnUnknownViewWhenRequestingItsRenderPageThenItIsNotFound()
    {
        using var client = api.CreateClient();

        using var response = await client.GetAsync($"/internal/render/views/{Guid.CreateVersion7()}");

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
    }

    [Test]
    [DisplayName("given an app view when requesting its entry with the view id then the settings and data are injected")]
    public async Task GivenAnAppViewWhenRequestingItsEntryWithTheViewIdThenTheSettingsAndDataAreInjected()
    {
        var apps = await api.AddAppsAsync(1);
        api.WriteAppFile("cycle-1", "index.html", AppDocument);
        using var client = api.CreateClient();

        var html = await client.GetStringAsync($"/internal/apps/cycle-1/index.html?view={apps[0].Views[0].Id.Value}");

        await Assert.That(html.Contains("window.settings=payload.settings", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("cycle view", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given an unknown view id when requesting an app entry then the file is served without a payload")]
    public async Task GivenAnUnknownViewIdWhenRequestingAnAppEntryThenTheFileIsServedWithoutAPayload()
    {
        await api.AddAppsAsync(1);
        api.WriteAppFile("cycle-1", "index.html", AppDocument);
        using var client = api.CreateClient();

        var html = await client.GetStringAsync($"/internal/apps/cycle-1/index.html?view={Guid.CreateVersion7()}");

        await Assert.That(html).IsEqualTo(AppDocument);
    }
}
