using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Infrastructure.Apps.Options;
using EinkTerminal.Infrastructure.Apps.Packaging;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppPackageStoreTests
{
    [Test]
    [DisplayName("given a valid zip when extracted then the declared files exist")]
    public async Task GivenAValidZipWhenExtractedThenTheDeclaredFilesExist()
    {
        using var root = new TempRoot();
        var store = Store(root);
        using var zip = new ZipBuilder()
            .WithText("app.json", "{}")
            .WithText("views/full.html", "<html></html>")
            .WithText("data.js", "function data(){}")
            .Build();

        await store.ExtractAsync("weather", zip, CancellationToken.None);

        await Assert.That(store.Exists("weather", "views/full.html")).IsTrue();
        await Assert.That(store.Exists("weather", "data.js")).IsTrue();
    }

    [Test]
    [DisplayName("given a zip with an escaping entry when extracted then it is not written")]
    public async Task GivenAZipWithAnEscapingEntryWhenExtractedThenItIsNotWritten()
    {
        using var root = new TempRoot();
        var store = Store(root);
        using var zip = new ZipBuilder()
            .WithText("app.json", "{}")
            .WithText("../escape.js", "stolen")
            .Build();

        await store.ExtractAsync("weather", zip, CancellationToken.None);

        var escaped = Path.Combine(root.Path, "escape.js");
        await Assert.That(File.Exists(escaped)).IsFalse();
    }

    [Test]
    [DisplayName("given a zip with a disallowed type when extracted then it is skipped")]
    public async Task GivenAZipWithADisallowedTypeWhenExtractedThenItIsSkipped()
    {
        using var root = new TempRoot();
        var store = Store(root);
        using var zip = new ZipBuilder()
            .WithText("app.json", "{}")
            .WithText("payload.exe", "mz")
            .Build();

        await store.ExtractAsync("weather", zip, CancellationToken.None);

        await Assert.That(store.Exists("weather", "payload.exe")).IsFalse();
    }

    [Test]
    [DisplayName("given an extracted file when read then it returns the content")]
    public async Task GivenAnExtractedFileWhenReadThenItReturnsTheContent()
    {
        using var root = new TempRoot();
        var store = Store(root);
        using var zip = new ZipBuilder().WithText("note.txt", "hello").Build();

        await store.ExtractAsync("weather", zip, CancellationToken.None);
        var content = await store.ReadTextAsync("weather", "note.txt", CancellationToken.None);

        await Assert.That(content).IsEqualTo("hello");
    }

    [Test]
    [DisplayName("given an existing app when re extracted then old files are replaced")]
    public async Task GivenAnExistingAppWhenReExtractedThenOldFilesAreReplaced()
    {
        using var root = new TempRoot();
        var store = Store(root);
        using var first = new ZipBuilder().WithText("old.js", "old").Build();
        using var second = new ZipBuilder().WithText("new.js", "new").Build();

        await store.ExtractAsync("weather", first, CancellationToken.None);
        await store.ExtractAsync("weather", second, CancellationToken.None);

        await Assert.That(store.Exists("weather", "old.js")).IsFalse();
        await Assert.That(store.Exists("weather", "new.js")).IsTrue();
    }

    [Test]
    [DisplayName("given an extracted app when deleted then the files are gone")]
    public async Task GivenAnExtractedAppWhenDeletedThenTheFilesAreGone()
    {
        using var root = new TempRoot();
        var store = Store(root);
        using var zip = new ZipBuilder().WithText("note.txt", "hello").Build();

        await store.ExtractAsync("weather", zip, CancellationToken.None);
        await store.DeleteAsync("weather", CancellationToken.None);

        await Assert.That(store.Exists("weather", "note.txt")).IsFalse();
    }

    private static AppPackageStore Store(TempRoot root)
    {
        var options = Options.Create(new AppsOptions { Root = root.Path });
        return new AppPackageStore(options);
    }

    private sealed class TempRoot : IDisposable
    {
        public TempRoot()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "eink-apps-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
    }
}
