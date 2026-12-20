using EinkTerminal.Application.Features.Rendering;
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
    [DisplayName("given a public base url when building a slide url then it uses the internal base url")]
    public async Task GivenAPublicBaseUrlWhenBuildingASlideUrlThenItUsesTheInternalBaseUrl()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");

        var url = builder.ForSlide(new SlideId(Guid.Empty));

        await Assert.That(url.ToString()).StartsWith("http://api.internal:5080/internal/render/slides/");
    }

    [Test]
    [DisplayName("given a public base url when building a pending url then it uses the internal base url")]
    public async Task GivenAPublicBaseUrlWhenBuildingAPendingUrlThenItUsesTheInternalBaseUrl()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");

        var url = builder.ForSystemPending("en");

        await Assert.That(url.ToString()).IsEqualTo("http://api.internal:5080/internal/render/system/pending?lang=en");
    }

    [Test]
    [DisplayName("given a public base url when building an app view url then it uses the internal base url")]
    public async Task GivenAPublicBaseUrlWhenBuildingAnAppViewUrlThenItUsesTheInternalBaseUrl()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");

        var url = builder.ForAppView("weather", "view/index.html", new SlideId(Guid.Empty), ViewPosition.Full);

        await Assert.That(url.ToString()).StartsWith("http://api.internal:5080/internal/apps/weather/");
    }

    [Test]
    [DisplayName("given a view when building its render url then it points to the internal view page")]
    public async Task GivenAViewWhenBuildingItsRenderUrlThenItPointsToTheInternalViewPage()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");
        var viewId = new ViewId(Guid.CreateVersion7());

        var url = builder.ForView(viewId);

        await Assert.That(url.ToString()).IsEqualTo($"http://api.internal:5080/internal/render/views/{viewId.Value}");
    }

    [Test]
    [DisplayName("given a view when building its standalone app url then it carries the view id")]
    public async Task GivenAViewWhenBuildingItsStandaloneAppUrlThenItCarriesTheViewId()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");
        var viewId = new ViewId(Guid.CreateVersion7());

        var url = builder.ForStandaloneAppView("weather", "view/index.html", viewId);

        await Assert.That(url.ToString()).IsEqualTo($"http://api.internal:5080/internal/apps/weather/view/index.html?view={viewId.Value}");
    }

    [Test]
    [DisplayName("given the dutch display language when building a pending url then it carries the language")]
    public async Task GivenTheDutchDisplayLanguageWhenBuildingAPendingUrlThenItCarriesTheLanguage()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");

        var url = builder.ForSystemPending("nl");

        await Assert.That(url.Query).IsEqualTo("?lang=nl");
    }

    [Test]
    [DisplayName("given a sleeping screen with a next slide when building its url then it carries the times night and next")]
    public async Task GivenASleepingScreenWithANextSlideWhenBuildingItsUrlThenItCarriesTheTimesNightAndNext()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");
        var screen = new SleepingScreen(new TimeOnly(12, 0), new TimeOnly(14, 17), new TimeOnly(13, 5), false, "Agenda");

        var url = builder.ForSystemSleeping(screen, "en");

        await Assert.That(url.AbsoluteUri).IsEqualTo(
            "http://api.internal:5080/internal/render/system/sleeping?from=12:00&until=14:17&now=13:05&night=false&next=Agenda&lang=en");
    }

    [Test]
    [DisplayName("given a sleeping screen without a next slide when building its url then next is left out")]
    public async Task GivenASleepingScreenWithoutANextSlideWhenBuildingItsUrlThenNextIsLeftOut()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");
        var screen = new SleepingScreen(new TimeOnly(22, 0), new TimeOnly(7, 0), new TimeOnly(23, 30), true, null);

        var url = builder.ForSystemSleeping(screen, "en");

        await Assert.That(url.AbsoluteUri).IsEqualTo(
            "http://api.internal:5080/internal/render/system/sleeping?from=22:00&until=07:00&now=23:30&night=true&lang=en");
    }

    [Test]
    [DisplayName("given a next slide name with spaces when building a sleeping url then the name is escaped")]
    public async Task GivenANextSlideNameWithSpacesWhenBuildingASleepingUrlThenTheNameIsEscaped()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");
        var screen = new SleepingScreen(new TimeOnly(9, 0), new TimeOnly(10, 0), new TimeOnly(9, 30), false, "Weer & wind");

        var url = builder.ForSystemSleeping(screen, "en");

        await Assert.That(url.AbsoluteUri).EndsWith("&next=Weer%20%26%20wind&lang=en");
    }

    [Test]
    [DisplayName("given an app count when building the nothing scheduled url then it carries the count")]
    public async Task GivenAnAppCountWhenBuildingTheNothingScheduledUrlThenItCarriesTheCount()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");

        var url = builder.ForSystemNothingScheduled(3, "en");

        await Assert.That(url.AbsoluteUri).IsEqualTo("http://api.internal:5080/internal/render/system/nothing-scheduled?apps=3&lang=en");
    }

    [Test]
    [DisplayName("given a reason when building the error url then the reason is escaped")]
    public async Task GivenAReasonWhenBuildingTheErrorUrlThenTheReasonIsEscaped()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");

        var url = builder.ForSystemError("time out", "en");

        await Assert.That(url.AbsoluteUri).IsEqualTo("http://api.internal:5080/internal/render/system/error?reason=time%20out&lang=en");
    }

    [Test]
    [DisplayName("given a device state when building the state view url then the state round trips")]
    public async Task GivenADeviceStateWhenBuildingTheStateViewUrlThenTheStateRoundTrips()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");
        var viewId = new ViewId(Guid.CreateVersion7());
        var state = SampleState();

        var url = builder.ForStateView(viewId, state);
        var query = Uri.UnescapeDataString(url.Query["?state=".Length..]);

        await Assert.That(url.AbsolutePath).IsEqualTo($"/internal/render/views/{viewId.Value}");
        await Assert.That(DeviceScreenState.TryParse(query)).IsEqualTo(state);
    }

    [Test]
    [DisplayName("given a device state when building the standalone app url then it carries view and state")]
    public async Task GivenADeviceStateWhenBuildingTheStandaloneAppUrlThenItCarriesViewAndState()
    {
        var builder = BuilderWith("http://api.internal:5080", "https://eink.example.com");
        var viewId = new ViewId(Guid.CreateVersion7());

        var url = builder.ForStandaloneAppView("weather", "index.html", viewId, SampleState());

        await Assert.That(url.AbsoluteUri).StartsWith($"http://api.internal:5080/internal/apps/weather/index.html?view={viewId.Value}&state=");
    }

    private static DeviceScreenState SampleState() => new(
        DeviceScreenState.SleepingState,
        new DateTimeOffset(2026, 12, 14, 13, 5, 0, TimeSpan.FromHours(1)),
        new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.FromHours(1)),
        new DateTimeOffset(2026, 12, 14, 14, 17, 0, TimeSpan.FromHours(1)),
        "Agenda",
        2,
        "Europe/Amsterdam");
}
