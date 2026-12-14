using System.Text.Json;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppDomainTests
{
    private static readonly AppSource Source = new(SourceType.Zip, "weather.zip", DateTimeOffset.UnixEpoch);

    [Test]
    [DisplayName("given a valid import when created then the app is ok")]
    public async Task GivenAValidImportWhenCreatedThenTheAppIsOk()
    {
        using var manifest = JsonDocument.Parse("{}");

        var app = App.CreateOk("weather", "Weather", "1.0.0", "/apps/weather", manifest, Source);

        await Assert.That(app.Status).IsEqualTo(AppStatus.Ok);
        await Assert.That(app.Slug).IsEqualTo("weather");
        await Assert.That(app.Version).IsEqualTo("1.0.0");
    }

    [Test]
    [DisplayName("given a failed import when created then the app is broken with the error")]
    public async Task GivenAFailedImportWhenCreatedThenTheAppIsBrokenWithTheError()
    {
        using var manifest = JsonDocument.Parse("{}");

        var app = App.CreateBroken("weather", "/apps/weather", manifest, Source, "missing file");

        await Assert.That(app.Status).IsEqualTo(AppStatus.Broken);
        await Assert.That(app.LastError).IsEqualTo("missing file");
    }

    [Test]
    [DisplayName("given an app when a secret is set twice then it is updated in place")]
    public async Task GivenAnAppWhenASecretIsSetTwiceThenItIsUpdatedInPlace()
    {
        var app = NewApp();

        app.SetSecret("apiKey", "protected:one");
        app.SetSecret("apiKey", "protected:two");

        await Assert.That(app.Secrets.Count).IsEqualTo(1);
        await Assert.That(app.Secrets[0].ProtectedValue).IsEqualTo("protected:two");
    }

    [Test]
    [DisplayName("given an app with secrets when pruned then only kept keys remain")]
    public async Task GivenAnAppWithSecretsWhenPrunedThenOnlyKeptKeysRemain()
    {
        var app = NewApp();
        app.SetSecret("apiKey", "protected:a");
        app.SetSecret("legacy", "protected:b");

        app.PruneSecrets(new HashSet<string> { "apiKey" });

        await Assert.That(app.Secrets.Count).IsEqualTo(1);
        await Assert.That(app.Secrets[0].Key).IsEqualTo("apiKey");
    }

    [Test]
    [DisplayName("given a cache entry when within its ttl then it is fresh")]
    public async Task GivenACacheEntryWhenWithinItsTtlThenItIsFresh()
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
