using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppUsageCountTests
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    [Test]
    [DisplayName("given placements of two views when counted then they are summed per app")]
    public async Task GivenPlacementsOfTwoViewsWhenCountedThenTheyAreSummedPerApp()
    {
        var weather = NewApp("weather", "full", "half");
        var clock = NewApp("clock", "main");
        var placed = new[] { weather.Views[0].Id, weather.Views[0].Id, weather.Views[1].Id, clock.Views[0].Id };

        var counts = AppUsageQuery.CountPlacements([weather, clock], placed);

        await Assert.That(counts[weather.Id]).IsEqualTo(3);
        await Assert.That(counts[clock.Id]).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given views chosen for both state screens when listing them then both are returned")]
    public async Task GivenViewsChosenForBothStateScreensWhenListingThemThenBothAreReturned()
    {
        var weather = NewApp("weather", "full", "half");
        var settings = SystemSettings.Create(60, 3600, 1, weather.Views[0].Id, weather.Views[1].Id).Value;

        var chosen = AppUsageQuery.ChosenScreenViewIds(settings);

        await Assert.That(chosen.Count).IsEqualTo(2);
        await Assert.That(chosen.Contains(weather.Views[0].Id)).IsTrue();
        await Assert.That(chosen.Contains(weather.Views[1].Id)).IsTrue();
    }

    [Test]
    [DisplayName("given no settings when listing chosen state screens then none are returned")]
    public async Task GivenNoSettingsWhenListingChosenStateScreensThenNoneAreReturned()
    {
        var chosen = AppUsageQuery.ChosenScreenViewIds(null);

        await Assert.That(chosen.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a view chosen as state screen when counted then it adds to the used in count")]
    public async Task GivenAViewChosenAsStateScreenWhenCountedThenItAddsToTheUsedInCount()
    {
        var weather = NewApp("weather", "full");
        var settings = SystemSettings.Create(60, 3600, 1, weather.Views[0].Id, null).Value;

        var counts = AppUsageQuery.CountPlacements([weather], [weather.Views[0].Id, .. AppUsageQuery.ChosenScreenViewIds(settings)]);

        await Assert.That(counts[weather.Id]).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given an app without placements when counted then the count is zero")]
    public async Task GivenAnAppWithoutPlacementsWhenCountedThenTheCountIsZero()
    {
        var weather = NewApp("weather", "full");

        var counts = AppUsageQuery.CountPlacements([weather], []);

        await Assert.That(counts[weather.Id]).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given an app when summarized then the used in count is filled")]
    public async Task GivenAnAppWhenSummarizedThenTheUsedInCountIsFilled()
    {
        var weather = NewApp("weather", "full");

        var summary = AppMapper.ToSummary(weather, 4);

        await Assert.That(summary.UsedInCount).IsEqualTo(4);
        await Assert.That(summary.ViewCount).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given an app with full and half views when summarized then each layout is listed once")]
    public async Task GivenAnAppWithFullAndHalfViewsWhenSummarizedThenEachLayoutIsListedOnce()
    {
        var weather = App.CreateOk("weather", "weather", "1.0.0", "/apps/weather", JsonDocument.Parse("{}"), Source);
        weather.ReplaceViews(
        [
            View.Create("today", "today", Template.Half, "today.html"),
            View.Create("week", "week", Template.Full, "week.html"),
            View.Create("rain", "rain", Template.Half, "rain.html"),
        ]);

        var summary = AppMapper.ToSummary(weather, 0);

        await Assert.That(summary.Templates).IsEquivalentTo(new[] { Template.Full, Template.Half });
    }

    private static App NewApp(string slug, params string[] viewKeys)
    {
        var manifest = JsonDocument.Parse("{}");
        var app = App.CreateOk(slug, slug, "1.0.0", $"/apps/{slug}", manifest, Source);
        app.ReplaceViews(viewKeys.Select(key => View.Create(key, key, default, $"{key}.html")));
        return app;
    }
}
