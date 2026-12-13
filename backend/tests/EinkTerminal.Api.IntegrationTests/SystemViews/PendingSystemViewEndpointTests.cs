using EinkTerminal.Api.IntegrationTests.Fixtures;
using Microsoft.AspNetCore.Hosting;

namespace EinkTerminal.Api.IntegrationTests.SystemViews;

public sealed class PendingSystemViewEndpointTests
{
    [Test]
    public async Task Given_a_public_base_url_when_requesting_the_pending_view_then_the_public_url_is_shown()
    {
        var api = new PublicBaseUrlApi();
        await api.InitializeAsync();

        try
        {
            using var client = api.CreateClient();

            var html = await client.GetStringAsync("/internal/render/system/pending");

            await Assert.That(html.Contains("https://public.eink.test", StringComparison.Ordinal)).IsTrue();
            await Assert.That(html.Contains("http://eink.test", StringComparison.Ordinal)).IsFalse();
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    private sealed class PublicBaseUrlApi : EinkTerminalApi
    {
        protected override void ConfigureApp(IWebHostBuilder builder)
        {
            base.ConfigureApp(builder);
            builder.UseSetting("EinkTerminal:PublicBaseUrl", "https://public.eink.test");
        }
    }
}
