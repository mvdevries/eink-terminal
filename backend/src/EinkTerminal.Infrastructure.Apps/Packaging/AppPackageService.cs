using System.IO.Compression;
using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Apps.Manifest;
using EinkTerminal.Infrastructure.Apps.Options;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Apps.Packaging;

public sealed class AppPackageService(
    IAppPackageStore store,
    AppManifestValidator validator,
    IOptions<AppsOptions> options) : IAppPackageService
{
    private readonly AppsOptions _options = options.Value;

    public async Task<AppStageResult> StageAsync(Stream package, CancellationToken cancellationToken)
    {
        await using var buffer = new MemoryStream();
        await package.CopyToAsync(buffer, cancellationToken);

        if (buffer.Length == 0)
        {
            return Hard(AppErrors.PackageEmpty());
        }

        string? manifestText;

        try
        {
            manifestText = ReadManifestText(buffer);
        }
        catch (InvalidDataException)
        {
            return Hard(AppErrors.PackageNotZip());
        }

        if (manifestText is null)
        {
            return Hard(AppErrors.ManifestMissing());
        }

        var manifestResult = AppManifestReader.Read(manifestText);

        if (manifestResult.IsFailure)
        {
            return new AppStageResult(true, null, null, null, manifestResult.Error, null);
        }

        var rawManifest = JsonDocument.Parse(manifestText);
        var validation = validator.Validate(manifestResult.Value);

        if (validation.IsFailure)
        {
            var slug = manifestResult.Value.Slug;
            var path = slug is null ? null : AppDirectory(slug);
            return new AppStageResult(true, slug, rawManifest, null, validation.Error, path);
        }

        var model = validation.Value;

        string appPath;

        try
        {
            appPath = await store.ExtractAsync(model.Slug, buffer, cancellationToken);
        }
        catch (AppPackageException ex)
        {
            return new AppStageResult(true, model.Slug, rawManifest, null, MapPackageError(ex), AppDirectory(model.Slug));
        }

        foreach (var file in model.Files)
        {
            if (!store.Exists(model.Slug, file))
            {
                return new AppStageResult(true, model.Slug, rawManifest, null, AppErrors.FileMissing(file), appPath);
            }
        }

        return new AppStageResult(true, model.Slug, rawManifest, model, null, appPath);
    }

    public Task DeleteAsync(string slug, CancellationToken cancellationToken) =>
        store.DeleteAsync(slug, cancellationToken);

    private static string? ReadManifestText(Stream buffer)
    {
        buffer.Seek(0, SeekOrigin.Begin);
        using var archive = new ZipArchive(buffer, ZipArchiveMode.Read, leaveOpen: true);

        var entry = archive.GetEntry(AppPaths.ManifestFileName)
            ?? archive.Entries.FirstOrDefault(candidate =>
                string.Equals(candidate.FullName, AppPaths.ManifestFileName, StringComparison.OrdinalIgnoreCase));

        if (entry is null)
        {
            return null;
        }

        using var reader = new StreamReader(entry.Open());
        return reader.ReadToEnd();
    }

    private static Domain.Common.Error MapPackageError(AppPackageException ex) => ex.Reason switch
    {
        "not_zip" => AppErrors.PackageNotZip(),
        "entry_too_large" => AppErrors.PackageTooLarge(),
        "package_too_large" => AppErrors.PackageTooLarge(),
        "too_many_entries" => AppErrors.PackageTooManyEntries(),
        "path_escape" => AppErrors.FilePathUnsafe(ex.Message),
        _ => AppErrors.PackageNotZip(),
    };

    private static AppStageResult Hard(Domain.Common.Error error) =>
        new(false, null, null, null, error, null);

    private string AppDirectory(string slug) => Path.GetFullPath(Path.Combine(_options.Root, slug));
}
