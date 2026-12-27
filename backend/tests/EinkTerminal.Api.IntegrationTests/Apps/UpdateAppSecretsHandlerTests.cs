using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Api.IntegrationTests.Apps;

[ClassDataSource<SharedDatabase>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(UpdateAppSecretsHandlerTests))]
public sealed class UpdateAppSecretsHandlerTests(SharedDatabase shared)
{
    private const string Manifest =
        """{"data":{"entry":"data.js","ttl":300},"secrets":[{"key":"apiKey","label":"API key"}]}""";

    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    private readonly CountingScriptRunner _scriptRunner = new();

    private TestDatabase Database => shared.Database;

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public Task ResetAsync() => Database.ResetAsync();

    [Test]
    [DisplayName("given cached data when a secret is saved then the next read fetches again and the cache of another app stays")]
    public async Task GivenCachedDataWhenASecretIsSavedThenTheNextReadFetchesAgainAndTheCacheOfAnotherAppStays()
    {
        var app = NewApp("first");
        var otherApp = NewApp("second");
        await Database.PersistAsync(app, otherApp);
        var runBefore = await ReadRunNumberAsync(app);
        var otherRunBefore = await ReadRunNumberAsync(otherApp);
        var cachedRun = await ReadRunNumberAsync(app);

        var saved = await SaveSecretAsync(app);
        var runAfter = await ReadRunNumberAsync(app);
        var otherRunAfter = await ReadRunNumberAsync(otherApp);

        await Assert.That(saved.IsSuccess).IsTrue();
        await Assert.That(cachedRun).IsEqualTo(runBefore);
        await Assert.That(runAfter).IsNotEqualTo(runBefore);
        await Assert.That(otherRunAfter).IsEqualTo(otherRunBefore);
    }

    private async Task<int> ReadRunNumberAsync(App app)
    {
        await using var context = Database.CreateContext();
        var service = new AppDataService(
            context,
            new ScriptOnlyPackageStore(),
            _scriptRunner,
            new PlainSecretProtector(),
            new EnglishDisplayLanguage(),
            TimeProvider.System);

        var result = await service.GetDataAsync(app.Id.Value, CancellationToken.None);

        return result.Value.RootElement.GetProperty("run").GetInt32();
    }

    private async Task<Result> SaveSecretAsync(App app)
    {
        await using var context = Database.CreateContext();
        var secrets = new Dictionary<string, string?> { ["apiKey"] = "test-key" };

        return await new UpdateAppSecretsHandler(context, new PlainSecretProtector())
            .HandleAsync(app.Id.Value, secrets, CancellationToken.None);
    }

    private static App NewApp(string slug) =>
        App.CreateOk(slug, slug, "1.0.0", $"/apps/{slug}", JsonDocument.Parse(Manifest), Source);

    private sealed class CountingScriptRunner : IDataScriptRunner
    {
        private int _runs;

        public Task<Result<JsonDocument>> RunAsync(
            string script,
            JsonDocument settings,
            JsonDocument secrets,
            IReadOnlyCollection<string> allowedHosts,
            CancellationToken cancellationToken)
        {
            _runs++;
            return Task.FromResult<Result<JsonDocument>>(JsonSerializer.SerializeToDocument(new { run = _runs }));
        }
    }

    private sealed class ScriptOnlyPackageStore : IAppPackageStore
    {
        public Task<string?> ReadTextAsync(string slug, string relativePath, CancellationToken cancellationToken) =>
            Task.FromResult<string?>("script");

        public Task<string> ExtractAsync(string slug, Stream zip, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public bool Exists(string slug, string relativePath) => throw new NotSupportedException();

        public Task DeleteAsync(string slug, CancellationToken cancellationToken) => throw new NotSupportedException();
    }

    private sealed class PlainSecretProtector : ISecretProtector
    {
        public string Protect(string plaintext) => plaintext;

        public string Unprotect(string protectedValue) => protectedValue;
    }

    private sealed class EnglishDisplayLanguage : IDisplayLanguageSource
    {
        public Task<string> GetAsync(CancellationToken cancellationToken = default) => Task.FromResult("en");
    }
}
