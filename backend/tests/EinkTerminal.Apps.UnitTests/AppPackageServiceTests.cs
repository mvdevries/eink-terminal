using EinkTerminal.Application.Ports;
using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Infrastructure.Apps.Manifest;
using EinkTerminal.Infrastructure.Apps.Options;
using EinkTerminal.Infrastructure.Apps.Packaging;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppPackageServiceTests
{
    private const string ValidManifest =
        "{\"slug\":\"weather\",\"name\":\"Weather\",\"version\":\"1.0.0\",\"files\":[\"views/full.html\"]," +
        "\"views\":[{\"key\":\"full\",\"name\":\"Full\",\"template\":\"full\",\"entry\":\"views/full.html\"}]}";

    [Test]
    [DisplayName("given a store that reports too many entries when staged then it returns a mapped error")]
    public async Task GivenAStoreThatReportsTooManyEntriesWhenStagedThenItReturnsAMappedError()
    {
        var service = Service(new ThrowingStore("too_many_entries"));
        using var zip = ValidZip();

        var result = await service.StageAsync(zip, CancellationToken.None);

        await Assert.That(result.ValidationError).IsNotNull();
        await Assert.That(result.ValidationError!.Code).IsEqualTo("app.package.too_many_entries");
    }

    [Test]
    [DisplayName("given a store that reports an oversized entry when staged then it returns a package too large error")]
    public async Task GivenAStoreThatReportsAnOversizedEntryWhenStagedThenItReturnsAPackageTooLargeError()
    {
        var service = Service(new ThrowingStore("entry_too_large"));
        using var zip = ValidZip();

        var result = await service.StageAsync(zip, CancellationToken.None);

        await Assert.That(result.ValidationError).IsNotNull();
        await Assert.That(result.ValidationError!.Code).IsEqualTo("app.package.too_large");
    }

    [Test]
    [DisplayName("given a store that reports a path escape when staged then it returns a file path unsafe error")]
    public async Task GivenAStoreThatReportsAPathEscapeWhenStagedThenItReturnsAFilePathUnsafeError()
    {
        var service = Service(new ThrowingStore("path_escape"));
        using var zip = ValidZip();

        var result = await service.StageAsync(zip, CancellationToken.None);

        await Assert.That(result.ValidationError).IsNotNull();
        await Assert.That(result.ValidationError!.Code).IsEqualTo("app.file.path_unsafe");
    }

    private static MemoryStream ValidZip() =>
        new ZipBuilder()
            .WithText("app.json", ValidManifest)
            .WithText("views/full.html", "<html></html>")
            .Build();

    private static AppPackageService Service(IAppPackageStore store)
    {
        var options = Options.Create(new AppsOptions());
        var validator = new AppManifestValidator(options);
        return new AppPackageService(store, validator, options);
    }

    private sealed class ThrowingStore(string reason) : IAppPackageStore
    {
        public Task<string> ExtractAsync(string slug, Stream zip, CancellationToken cancellationToken) =>
            throw new AppPackageException(reason);

        public Task<string?> ReadTextAsync(string slug, string relativePath, CancellationToken cancellationToken) =>
            Task.FromResult<string?>(null);

        public bool Exists(string slug, string relativePath) => true;

        public Task DeleteAsync(string slug, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
