using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppUsageCountTests
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    [Test]
    public async Task given_placements_of_two_views_when_counted_then_they_are_summed_per_app()
    {
        var weather = NewApp("weather", "full", "half");
        var clock = NewApp("clock", "main");
        var placed = new[] { weather.Views[0].Id, weather.Views[0].Id, weather.Views[1].Id, clock.Views[0].Id };

        var counts = AppUsageQuery.CountPlacements([weather, clock], placed);

        await Assert.That(counts[weather.Id]).IsEqualTo(3);
        await Assert.That(counts[clock.Id]).IsEqualTo(1);
    }

    [Test]
    public async Task given_an_app_without_placements_when_counted_then_the_count_is_zero()
    {
        var weather = NewApp("weather", "full");

        var counts = AppUsageQuery.CountPlacements([weather], []);

        await Assert.That(counts[weather.Id]).IsEqualTo(0);
    }

    [Test]
    public async Task given_an_app_when_summarized_then_the_used_in_count_is_filled()
    {
        var weather = NewApp("weather", "full");

        var summary = AppMapper.ToSummary(weather, 4);

        await Assert.That(summary.UsedInCount).IsEqualTo(4);
        await Assert.That(summary.ViewCount).IsEqualTo(1);
    }

    private static App NewApp(string slug, params string[] viewKeys)
    {
        var manifest = JsonDocument.Parse("{}");
        var app = App.CreateOk(slug, slug, "1.0.0", $"/apps/{slug}", manifest, Source);
        app.ReplaceViews(viewKeys.Select(key => View.Create(key, key, default, $"{key}.html")));
        return app;
    }
}
