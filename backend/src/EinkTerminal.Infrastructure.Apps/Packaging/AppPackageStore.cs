using System.IO.Compression;
using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Apps.Options;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Apps.Packaging;

public sealed class AppPackageStore(IOptions<AppsOptions> options) : IAppPackageStore
{
    private readonly AppsOptions _options = options.Value;

    public async Task<string> ExtractAsync(string slug, Stream zip, CancellationToken cancellationToken)
    {
        var appPath = AppDirectory(slug);
        var staging = appPath + ".staging";

        if (Directory.Exists(staging))
        {
            Directory.Delete(staging, recursive: true);
        }

        Directory.CreateDirectory(staging);

        try
        {
            await ExtractEntriesAsync(zip, staging, cancellationToken);

            if (Directory.Exists(appPath))
            {
                Directory.Delete(appPath, recursive: true);
            }

            Directory.Move(staging, appPath);
        }
        catch
        {
            if (Directory.Exists(staging))
            {
                Directory.Delete(staging, recursive: true);
            }

            throw;
        }

        return appPath;
    }

    public async Task<string?> ReadTextAsync(string slug, string relativePath, CancellationToken cancellationToken)
    {
        if (!TryResolve(slug, relativePath, out var fullPath) || !File.Exists(fullPath))
        {
            return null;
        }

        return await File.ReadAllTextAsync(fullPath, cancellationToken);
    }

    public bool Exists(string slug, string relativePath) =>
        TryResolve(slug, relativePath, out var fullPath) && File.Exists(fullPath);

    public Task DeleteAsync(string slug, CancellationToken cancellationToken)
    {
        var appPath = AppDirectory(slug);

        if (Directory.Exists(appPath))
        {
            Directory.Delete(appPath, recursive: true);
        }

        return Task.CompletedTask;
    }

    private async Task ExtractEntriesAsync(Stream zip, string targetRoot, CancellationToken cancellationToken)
    {
        if (zip.CanSeek)
        {
            zip.Seek(0, SeekOrigin.Begin);
        }

        using var archive = OpenArchive(zip);

        var entryCount = 0;
        long totalBytes = 0;

        foreach (var entry in archive.Entries)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (IsDirectoryEntry(entry))
            {
                continue;
            }

            if (++entryCount > _options.MaxZipEntries)
            {
                throw new AppPackageException("too_many_entries");
            }

            var relativePath = AppPaths.Normalize(entry.FullName);

            if (!AppPaths.IsSafeRelativePath(relativePath))
            {
                continue;
            }

            if (!AppPaths.HasAllowedExtension(relativePath, _options.AllowedFileExtensions))
            {
                continue;
            }

            if (entry.Length > _options.MaxEntryBytes)
            {
                throw new AppPackageException("entry_too_large");
            }

            totalBytes += entry.Length;

            if (totalBytes > _options.MaxTotalBytes)
            {
                throw new AppPackageException("package_too_large");
            }

            await WriteEntryAsync(entry, targetRoot, relativePath, cancellationToken);
        }
    }

    private async Task WriteEntryAsync(
        ZipArchiveEntry entry,
        string targetRoot,
        string relativePath,
        CancellationToken cancellationToken)
    {
        var destination = Path.GetFullPath(Path.Combine(targetRoot, relativePath));
        var rootWithSeparator = EnsureTrailingSeparator(targetRoot);

        if (!destination.StartsWith(rootWithSeparator, StringComparison.Ordinal))
        {
            throw new AppPackageException("path_escape");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);

        await using var entryStream = entry.Open();
        await using var fileStream = new FileStream(destination, FileMode.Create, FileAccess.Write, FileShare.None);
        await CopyGuardedAsync(entryStream, fileStream, cancellationToken);
    }

    private async Task CopyGuardedAsync(Stream source, Stream destination, CancellationToken cancellationToken)
    {
        var buffer = new byte[81920];
        long written = 0;
        int read;

        while ((read = await source.ReadAsync(buffer, cancellationToken)) > 0)
        {
            written += read;

            if (written > _options.MaxEntryBytes)
            {
                throw new AppPackageException("entry_too_large");
            }

            await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
        }
    }

    private static ZipArchive OpenArchive(Stream zip)
    {
        try
        {
            return new ZipArchive(zip, ZipArchiveMode.Read, leaveOpen: true);
        }
        catch (InvalidDataException)
        {
            throw new AppPackageException("not_zip");
        }
    }

    private bool TryResolve(string slug, string relativePath, out string fullPath)
    {
        fullPath = string.Empty;

        if (!AppPaths.IsSafeRelativePath(relativePath))
        {
            return false;
        }

        var appPath = AppDirectory(slug);
        var candidate = Path.GetFullPath(Path.Combine(appPath, AppPaths.Normalize(relativePath)));

        if (!candidate.StartsWith(EnsureTrailingSeparator(appPath), StringComparison.Ordinal))
        {
            return false;
        }

        fullPath = candidate;
        return true;
    }

    private string AppDirectory(string slug) => Path.GetFullPath(Path.Combine(_options.Root, slug));

    private static string EnsureTrailingSeparator(string path) =>
        path.EndsWith(Path.DirectorySeparatorChar) ? path : path + Path.DirectorySeparatorChar;

    private static bool IsDirectoryEntry(ZipArchiveEntry entry) =>
        entry.FullName.EndsWith('/') || string.IsNullOrEmpty(entry.Name);
}
