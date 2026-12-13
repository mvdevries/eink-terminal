using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Features.Apps;

public static class AppErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("app.not_found", $"No app exists with id '{id}'.");

    public static Error ManifestMissing() =>
        Error.Invalid("app.manifest.missing", "The package does not contain an 'app.json' manifest.");

    public static Error ManifestUnreadable() =>
        Error.Invalid("app.manifest.unreadable", "The 'app.json' manifest is not valid JSON.");

    public static Error ManifestFieldMissing(string field) =>
        Error.Invalid("app.manifest.field_missing", $"The manifest field '{field}' is required.");

    public static Error ManifestFieldInvalid(string field) =>
        Error.Invalid("app.manifest.field_invalid", $"The manifest field '{field}' is invalid.");

    public static Error FileMissing(string relativePath) =>
        Error.Invalid("app.file.missing", $"The declared file '{relativePath}' is missing from the package.");

    public static Error FilePathUnsafe(string relativePath) =>
        Error.Invalid("app.file.path_unsafe", $"The file path '{relativePath}' escapes the app directory.");

    public static Error FileTypeNotAllowed(string relativePath) =>
        Error.Invalid("app.file.type_not_allowed", $"The file type of '{relativePath}' is not allowed.");

    public static Error PackageEmpty() =>
        Error.Invalid("app.package.empty", "The uploaded package is empty.");

    public static Error PackageNotZip() =>
        Error.Invalid("app.package.not_zip", "The uploaded package is not a valid zip archive.");

    public static Error PackageTooLarge() =>
        Error.Invalid("app.package.too_large", "The uploaded package exceeds the allowed size.");

    public static Error PackageTooManyEntries() =>
        Error.Invalid("app.package.too_many_entries", "The package contains too many files.");

    public static Error SettingRequired(string key) =>
        Error.Invalid("app.setting.required", $"The setting '{key}' is required.");

    public static Error SettingOutOfRange(string key) =>
        Error.Invalid("app.setting.out_of_range", $"The setting '{key}' is out of its allowed range.");

    public static Error SettingNotInSchema(string key) =>
        Error.Invalid("app.setting.unknown", $"The setting '{key}' is not part of the app schema.");

    public static Error SettingNotADictionary(string key) =>
        Error.Invalid("app.setting.dictionary_invalid", $"The setting '{key}' must be a list of names with text values.");

    public static Error SecretNotADictionary(string key) =>
        Error.Invalid("app.secret.dictionary_invalid", $"The secret '{key}' must be a list of names with text values.");

    public static Error SecretNotInSchema(string key) =>
        Error.Invalid("app.secret.unknown", $"The secret '{key}' is not part of the app schema.");

    public static Error InUse() =>
        Error.Conflict("app.in_use", "The app is used in one or more slides and cannot be deleted.");

    public static Error DataScriptFailed(string reason) =>
        Error.Invalid("app.data_script.failed", $"The data script failed: {reason}");

    public static Error DataScriptTimedOut() =>
        Error.Invalid("app.data_script.timed_out", "The data script exceeded its time limit.");

    public static Error DataScriptOutputTooLarge() =>
        Error.Invalid("app.data_script.output_too_large", "The data script produced too much output.");

    public static Error DataScriptNoEntry() =>
        Error.Invalid("app.data_script.no_entry", "The data script does not define a 'data' function.");

    public static Error DataHostNotAllowed(string host) =>
        Error.Invalid("app.data_script.host_not_allowed", $"The host '{host}' is not an allowed data source.");

    public static Error DataScriptHeaderInvalid(string header) =>
        Error.Invalid("app.data_script.header_invalid", $"The request header '{header}' is not allowed.");
}
