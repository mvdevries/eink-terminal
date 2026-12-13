using System.Net;

namespace EinkTerminal.Api.IntegrationTests.QuickCycles;

public sealed class InternalViewEndpointTests
{
    private const string AppDocument = "<!DOCTYPE html><html><head><title>Cycle</title></head><body>cycle view</body></html>";

    [Test]
    public async Task Given_an_app_view_when_requesting_its_render_page_then_it_frames_the_view_with_its_view_id()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            var apps = await api.AddAppsAsync(1);
            var viewId = apps[0].Views[0].Id.Value;
            using var client = api.CreateClient();

            var html = await client.GetStringAsync($"/internal/render/views/{viewId}");

            await Assert.That(html.StartsWith("<!DOCTYPE html>", StringComparison.Ordinal)).IsTrue();
            await Assert.That(html.Contains($"/internal/apps/cycle-1/index.html?view={viewId}", StringComparison.Ordinal)).IsTrue();
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    [Test]
    public async Task Given_an_unknown_view_when_requesting_its_render_page_then_it_is_not_found()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            using var client = api.CreateClient();

            using var response = await client.GetAsync($"/internal/render/views/{Guid.CreateVersion7()}");

            await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    [Test]
    public async Task Given_an_app_view_when_requesting_its_entry_with_the_view_id_then_the_settings_and_data_are_injected()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            var apps = await api.AddAppsAsync(1);
            api.WriteAppFile("cycle-1", "index.html", AppDocument);
            using var client = api.CreateClient();

            var html = await client.GetStringAsync($"/internal/apps/cycle-1/index.html?view={apps[0].Views[0].Id.Value}");

            await Assert.That(html.Contains("window.settings=payload.settings", StringComparison.Ordinal)).IsTrue();
            await Assert.That(html.Contains("cycle view", StringComparison.Ordinal)).IsTrue();
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    [Test]
    public async Task Given_an_unknown_view_id_when_requesting_an_app_entry_then_the_file_is_served_without_a_payload()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            await api.AddAppsAsync(1);
            api.WriteAppFile("cycle-1", "index.html", AppDocument);
            using var client = api.CreateClient();

            var html = await client.GetStringAsync($"/internal/apps/cycle-1/index.html?view={Guid.CreateVersion7()}");

            await Assert.That(html).IsEqualTo(AppDocument);
        }
        finally
        {
            await api.DisposeAsync();
        }
    }
}
