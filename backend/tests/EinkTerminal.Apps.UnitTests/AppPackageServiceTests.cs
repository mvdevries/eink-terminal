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
    public async Task given_a_store_that_reports_too_many_entries_when_staged_then_it_returns_a_mapped_error()
    {
        var service = Service(new ThrowingStore("too_many_entries"));
        using var zip = ValidZip();

        var result = await service.StageAsync(zip, CancellationToken.None);

        await Assert.That(result.ValidationError).IsNotNull();
        await Assert.That(result.ValidationError!.Code).IsEqualTo("app.package.too_many_entries");
    }

    [Test]
    public async Task given_a_store_that_reports_an_oversized_entry_when_staged_then_it_returns_a_package_too_large_error()
    {
        var service = Service(new ThrowingStore("entry_too_large"));
        using var zip = ValidZip();

        var result = await service.StageAsync(zip, CancellationToken.None);

        await Assert.That(result.ValidationError).IsNotNull();
        await Assert.That(result.ValidationError!.Code).IsEqualTo("app.package.too_large");
    }

    [Test]
    public async Task given_a_store_that_reports_a_path_escape_when_staged_then_it_returns_a_file_path_unsafe_error()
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
