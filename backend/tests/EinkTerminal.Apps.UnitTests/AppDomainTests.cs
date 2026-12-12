using System.Text.Json;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppDomainTests
{
    private static readonly AppSource Source = new(SourceType.Zip, "weather.zip", DateTimeOffset.UnixEpoch);

    [Test]
    public async Task given_a_valid_import_when_created_then_the_app_is_ok()
    {
        using var manifest = JsonDocument.Parse("{}");

        var app = App.CreateOk("weather", "Weather", "1.0.0", "/apps/weather", manifest, Source);

        await Assert.That(app.Status).IsEqualTo(AppStatus.Ok);
        await Assert.That(app.Slug).IsEqualTo("weather");
        await Assert.That(app.Version).IsEqualTo("1.0.0");
    }

    [Test]
    public async Task given_a_failed_import_when_created_then_the_app_is_broken_with_the_error()
    {
        using var manifest = JsonDocument.Parse("{}");

        var app = App.CreateBroken("weather", "/apps/weather", manifest, Source, "missing file");

        await Assert.That(app.Status).IsEqualTo(AppStatus.Broken);
        await Assert.That(app.LastError).IsEqualTo("missing file");
    }

    [Test]
    public async Task given_an_app_when_a_secret_is_set_twice_then_it_is_updated_in_place()
    {
        var app = NewApp();

        app.SetSecret("apiKey", "protected:one");
        app.SetSecret("apiKey", "protected:two");

        await Assert.That(app.Secrets.Count).IsEqualTo(1);
        await Assert.That(app.Secrets[0].ProtectedValue).IsEqualTo("protected:two");
    }

    [Test]
    public async Task given_an_app_with_secrets_when_pruned_then_only_kept_keys_remain()
    {
        var app = NewApp();
        app.SetSecret("apiKey", "protected:a");
        app.SetSecret("legacy", "protected:b");

        app.PruneSecrets(new HashSet<string> { "apiKey" });

        await Assert.That(app.Secrets.Count).IsEqualTo(1);
        await Assert.That(app.Secrets[0].Key).IsEqualTo("apiKey");
    }

    [Test]
    public async Task given_a_cache_entry_when_within_its_ttl_then_it_is_fresh()
    {
        using var data = JsonDocument.Parse("{}");
        var fetchedAt = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var cache = AppDataCache.Create(new AppId(Guid.NewGuid()), "hash", data, fetchedAt);

        await Assert.That(cache.IsFresh(fetchedAt.AddSeconds(30), 60)).IsTrue();
        await Assert.That(cache.IsFresh(fetchedAt.AddSeconds(90), 60)).IsFalse();
    }

    private static App NewApp()
    {
        var manifest = JsonDocument.Parse("{}");
        return App.CreateOk("weather", "Weather", "1.0.0", "/apps/weather", manifest, Source);
    }
}
