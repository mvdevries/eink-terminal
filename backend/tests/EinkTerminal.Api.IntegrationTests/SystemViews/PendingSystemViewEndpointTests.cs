using EinkTerminal.Api.IntegrationTests.Fixtures;
using Microsoft.AspNetCore.Hosting;

namespace EinkTerminal.Api.IntegrationTests.SystemViews;

public sealed class PendingSystemViewEndpointTests
{
    [Test]
    [DisplayName("given a public base url when requesting the pending view then the public url is shown")]
    public async Task GivenAPublicBaseUrlWhenRequestingThePendingViewThenThePublicUrlIsShown()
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
