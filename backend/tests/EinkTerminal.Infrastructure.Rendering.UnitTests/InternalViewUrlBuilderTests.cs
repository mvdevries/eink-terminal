using EinkTerminal.Application.Options;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Rendering.UnitTests;

public sealed class InternalViewUrlBuilderTests
{
    private static InternalViewUrlBuilder BuilderWith(string baseUrl, string publicBaseUrl)
    {
        var options = Options.Create(new EinkTerminalOptions
        {
            BaseUrl = baseUrl,
            PublicBaseUrl = publicBaseUrl,
        });

        return new InternalViewUrlBuilder(options);
    }

    [Test]
    public async Task given_a_public_base_url_when_building_a_slide_url_then_it_uses_the_internal_base_url()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");

        var url = builder.ForSlide(new SlideId(Guid.Empty));

        await Assert.That(url.ToString()).StartsWith("http://api.internal:5080/internal/render/slides/");
    }

    [Test]
    public async Task given_a_public_base_url_when_building_a_pending_url_then_it_uses_the_internal_base_url()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");

        var url = builder.ForSystemPending();

        await Assert.That(url.ToString()).IsEqualTo("http://api.internal:5080/internal/render/system/pending");
    }

    [Test]
    public async Task given_a_public_base_url_when_building_an_app_view_url_then_it_uses_the_internal_base_url()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");

        var url = builder.ForAppView("weather", "view/index.html", new SlideId(Guid.Empty), ViewPosition.Full);

        await Assert.That(url.ToString()).StartsWith("http://api.internal:5080/internal/apps/weather/");
    }

    [Test]
    public async Task given_a_view_when_building_its_render_url_then_it_points_to_the_internal_view_page()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");
        var viewId = new ViewId(Guid.CreateVersion7());

        var url = builder.ForView(viewId);

        await Assert.That(url.ToString()).IsEqualTo($"http://api.internal:5080/internal/render/views/{viewId.Value}");
    }

    [Test]
    public async Task given_a_view_when_building_its_standalone_app_url_then_it_carries_the_view_id()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");
        var viewId = new ViewId(Guid.CreateVersion7());

        var url = builder.ForStandaloneAppView("weather", "view/index.html", viewId);

        await Assert.That(url.ToString()).IsEqualTo($"http://api.internal:5080/internal/apps/weather/view/index.html?view={viewId.Value}");
    }
}
