using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Infrastructure.Apps.Options;
using EinkTerminal.Infrastructure.Apps.Packaging;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppPackageStoreTests
{
    [Test]
    public async Task given_a_valid_zip_when_extracted_then_the_declared_files_exist()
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
    public async Task given_a_zip_with_an_escaping_entry_when_extracted_then_it_is_not_written()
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
    public async Task given_a_zip_with_a_disallowed_type_when_extracted_then_it_is_skipped()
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
    public async Task given_an_extracted_file_when_read_then_it_returns_the_content()
    {
        using var root = new TempRoot();
        var store = Store(root);
        using var zip = new ZipBuilder().WithText("note.txt", "hello").Build();

        await store.ExtractAsync("weather", zip, CancellationToken.None);
        var content = await store.ReadTextAsync("weather", "note.txt", CancellationToken.None);

        await Assert.That(content).IsEqualTo("hello");
    }

    [Test]
    public async Task given_an_existing_app_when_re_extracted_then_old_files_are_replaced()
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
    public async Task given_an_extracted_app_when_deleted_then_the_files_are_gone()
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
