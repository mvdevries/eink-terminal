using System.Text.RegularExpressions;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Platform;
using EinkTerminal.Infrastructure.Apps.Options;
using EinkTerminal.Infrastructure.Apps.Packaging;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Apps.Manifest;

public sealed partial class AppManifestValidator(IOptions<AppsOptions> options)
{
    private static readonly string[] AllowedSettingTypes =
        ["string", "number", "boolean", "select", "textarea", "json", "dictionary"];

    private static readonly string[] AllowedSecretTypes = ["string", "dictionary"];

    private readonly AppsOptions _options = options.Value;

    public Result<AppManifestModel> Validate(AppManifest manifest)
    {
        if (string.IsNullOrWhiteSpace(manifest.Slug))
        {
            return AppErrors.ManifestFieldMissing("slug");
        }

        if (!SlugPattern().IsMatch(manifest.Slug) || manifest.Slug.Length > 64)
        {
            return AppErrors.ManifestFieldInvalid("slug");
        }

        if (string.IsNullOrWhiteSpace(manifest.Name))
        {
            return AppErrors.ManifestFieldMissing("name");
        }

        if (string.IsNullOrWhiteSpace(manifest.Version))
        {
            return AppErrors.ManifestFieldMissing("version");
        }

        if (manifest.Files is null || manifest.Files.Count == 0)
        {
            return AppErrors.ManifestFieldMissing("files");
        }

        var files = NormalizeFiles(manifest.Files);

        foreach (var file in files)
        {
            if (!AppPaths.IsSafeRelativePath(file))
            {
                return AppErrors.FilePathUnsafe(file);
            }

            if (!AppPaths.HasAllowedExtension(file, _options.AllowedFileExtensions))
            {
                return AppErrors.FileTypeNotAllowed(file);
            }
        }

        if (manifest.Views is null || manifest.Views.Count == 0)
        {
            return AppErrors.ManifestFieldMissing("views");
        }

        var viewsResult = ValidateViews(manifest.Views, files);

        if (viewsResult.IsFailure)
        {
            return viewsResult.Error;
        }

        var dataResult = ValidateData(manifest.Data, files, manifest.Settings);

        if (dataResult.IsFailure)
        {
            return dataResult.Error;
        }

        var schemaResult = ValidateSchema(manifest.Settings);
        if (schemaResult.IsSuccess)
        {
            schemaResult = ValidateSecretSchema(manifest.Secrets);
        }

        if (schemaResult.IsFailure)
        {
            return schemaResult.Error;
        }

        var translationsResult = ValidateTranslations(manifest);
        if (translationsResult.IsFailure)
        {
            return translationsResult.Error;
        }

        return new AppManifestModel(
            manifest.Slug,
            manifest.Name,
            manifest.Version,
            viewsResult.Value,
            MapFields(manifest.Settings),
            MapFields(manifest.Secrets),
            files,
            manifest.Data?.Entry is null ? null : AppPaths.Normalize(manifest.Data.Entry),
            manifest.Data?.Ttl,
            manifest.Data?.AllowedHosts ?? []);
    }

    private static List<string> NormalizeFiles(IReadOnlyList<string> files)
    {
        var normalized = new List<string>(files.Count);

        foreach (var file in files)
        {
            normalized.Add(AppPaths.Normalize(file));
        }

        return normalized;
    }

    private static Result<IReadOnlyList<AppViewModel>> ValidateViews(
        IReadOnlyList<ManifestView> views,
        IReadOnlyList<string> files)
    {
        var validated = new List<AppViewModel>(views.Count);

        foreach (var view in views)
        {
            if (string.IsNullOrWhiteSpace(view.Key))
            {
                return AppErrors.ManifestFieldMissing("views[].key");
            }

            if (string.IsNullOrWhiteSpace(view.Name))
            {
                return AppErrors.ManifestFieldMissing("views[].name");
            }

            if (!TryParseTemplate(view.Template, out var template))
            {
                return AppErrors.ManifestFieldInvalid("views[].template");
            }

            if (string.IsNullOrWhiteSpace(view.Entry))
            {
                return AppErrors.ManifestFieldMissing("views[].entry");
            }

            var entry = AppPaths.Normalize(view.Entry);

            if (!files.Contains(entry))
            {
                return AppErrors.FileMissing(entry);
            }

            var previewResult = ValidatePreview(view.Preview, files);
            if (previewResult.IsFailure)
            {
                return previewResult.Error;
            }

            validated.Add(new AppViewModel(view.Key, view.Name, template, entry));
        }

        return validated;
    }

    private static Result ValidatePreview(string? preview, IReadOnlyList<string> files)
    {
        if (preview is null)
        {
            return Result.Success();
        }

        var path = AppPaths.Normalize(preview);

        if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
        {
            return AppErrors.ManifestFieldInvalid("views[].preview");
        }

        return files.Contains(path) ? Result.Success() : AppErrors.FileMissing(path);
    }

    private static Result ValidateData(ManifestData? data, IReadOnlyList<string> files, IReadOnlyList<ManifestField>? settings)
    {
        if (data?.Entry is null)
        {
            return Result.Success();
        }

        if (!HostSettingsAreTextSettings(data.AllowedHostSettings, settings))
        {
            return AppErrors.ManifestFieldInvalid("data.allowedHostSettings");
        }

        var entry = AppPaths.Normalize(data.Entry);

        if (!AppPaths.IsSafeRelativePath(entry))
        {
            return AppErrors.FilePathUnsafe(entry);
        }

        return files.Contains(entry)
            ? Result.Success()
            : AppErrors.FileMissing(entry);
    }

    private static Result ValidateSchema(IReadOnlyList<ManifestField>? settings)
    {
        if (settings is null)
        {
            return Result.Success();
        }

        foreach (var field in settings)
        {
            if (string.IsNullOrWhiteSpace(field.Key))
            {
                return AppErrors.ManifestFieldMissing("settings[].key");
            }

            if (field.Key == AppSettingsJson.LocaleKey)
            {
                return AppErrors.ManifestFieldInvalid("settings[].key");
            }

            if (field.Type is not null && Array.IndexOf(AllowedSettingTypes, field.Type) < 0)
            {
                return AppErrors.ManifestFieldInvalid("settings[].type");
            }
        }

        return Result.Success();
    }

    private static bool HostSettingsAreTextSettings(IReadOnlyList<string>? hostSettings, IReadOnlyList<ManifestField>? settings)
    {
        if (hostSettings is null || hostSettings.Count == 0)
        {
            return true;
        }

        var textSettings = (settings ?? [])
            .Where(field => field.Key is not null && (field.Type ?? "string") == "string")
            .Select(field => field.Key!)
            .ToHashSet();

        return hostSettings.All(textSettings.Contains);
    }

    private static Result ValidateSecretSchema(IReadOnlyList<ManifestField>? secrets)
    {
        if (secrets is null)
        {
            return Result.Success();
        }

        foreach (var field in secrets)
        {
            if (string.IsNullOrWhiteSpace(field.Key))
            {
                return AppErrors.ManifestFieldMissing("secrets[].key");
            }

            if (field.Type is not null && Array.IndexOf(AllowedSecretTypes, field.Type) < 0)
            {
                return AppErrors.ManifestFieldInvalid("secrets[].type");
            }
        }

        return Result.Success();
    }

    private static Result ValidateTranslations(AppManifest manifest)
    {
        if (manifest.Translations is null)
        {
            return Result.Success();
        }

        foreach (var (language, translation) in manifest.Translations)
        {
            if (language == DisplayLanguages.Default || !DisplayLanguages.IsSupported(language) || translation is null)
            {
                return AppErrors.ManifestFieldInvalid("translations");
            }

            var entries = TranslationEntriesAreValid(translation.Views, KeysOf(manifest.Views?.Select(view => view.Key)))
                && TranslationEntriesAreValid(translation.Settings, KeysOf(manifest.Settings?.Select(field => field.Key)))
                && TranslationEntriesAreValid(translation.Secrets, KeysOf(manifest.Secrets?.Select(field => field.Key)));
            if (!entries || (translation.Name is not null && string.IsNullOrWhiteSpace(translation.Name)))
            {
                return AppErrors.ManifestFieldInvalid($"translations.{language}");
            }
        }

        return Result.Success();
    }

    private static HashSet<string> KeysOf(IEnumerable<string?>? keys) =>
        (keys ?? []).OfType<string>().ToHashSet(StringComparer.Ordinal);

    private static bool TranslationEntriesAreValid(IReadOnlyDictionary<string, string>? entries, HashSet<string> knownKeys) =>
        entries is null || entries.All(entry => knownKeys.Contains(entry.Key) && !string.IsNullOrWhiteSpace(entry.Value));

    private static IReadOnlyList<AppFieldModel> MapFields(IReadOnlyList<ManifestField>? fields)
    {
        if (fields is null || fields.Count == 0)
        {
            return [];
        }

        var mapped = new List<AppFieldModel>(fields.Count);

        foreach (var field in fields)
        {
            mapped.Add(new AppFieldModel(
                field.Key ?? string.Empty,
                field.Label,
                field.Type ?? "string",
                field.Required,
                field.Default,
                field.Options,
                field.Min,
                field.Max));
        }

        return mapped;
    }

    private static bool TryParseTemplate(string? value, out Template template)
    {
        switch (value?.ToLowerInvariant())
        {
            case "full":
                template = Template.Full;
                return true;
            case "half":
                template = Template.Half;
                return true;
            default:
                template = default;
                return false;
        }
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9-]*$")]
    private static partial Regex SlugPattern();
}
