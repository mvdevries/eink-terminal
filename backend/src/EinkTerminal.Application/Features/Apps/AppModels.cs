using System.Text.Json;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Features.Apps;

public sealed record AppManifestModel(
    string Slug,
    string Name,
    string Version,
    IReadOnlyList<AppViewModel> Views,
    IReadOnlyList<AppFieldModel> SettingsSchema,
    IReadOnlyList<AppFieldModel> SecretsSchema,
    IReadOnlyList<string> Files,
    string? DataEntry,
    int? DataTtlSeconds,
    IReadOnlyList<string> AllowedDataHosts);

public sealed record AppViewModel(string Key, string Name, Template Template, string Entry);

public sealed record AppFieldModel(
    string Key,
    string? Label,
    string Type,
    bool Required,
    JsonElement? Default,
    IReadOnlyList<string>? Options,
    double? Min,
    double? Max);

public sealed record AppStageResult(
    bool ManifestReadable,
    string? Slug,
    JsonDocument? RawManifest,
    AppManifestModel? Manifest,
    Error? ValidationError,
    string? Path);
