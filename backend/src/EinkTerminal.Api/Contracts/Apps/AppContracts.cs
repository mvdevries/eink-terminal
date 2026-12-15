using System.Text.Json;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Api.Contracts.Apps;

public sealed record AppSummaryResponse(
    Guid Id,
    string Slug,
    string Name,
    string Version,
    AppStatus Status,
    string? LastError,
    int ViewCount,
    int UsedInCount,
    IReadOnlyList<Template> Templates);

public sealed record AppResponse(
    Guid Id,
    string Slug,
    string Name,
    string Version,
    AppStatus Status,
    string? LastError,
    IReadOnlyList<ViewResponse> Views,
    IReadOnlyList<string> Files,
    IReadOnlyList<SettingFieldResponse> SettingsSchema,
    IReadOnlyList<SettingFieldResponse> SecretsSchema,
    JsonElement? Settings,
    IReadOnlyList<string> SecretKeysSet,
    AppSourceResponse Source,
    IReadOnlyList<UsedInResponse> UsedIn,
    int? DataTtlSeconds);

public sealed record ViewResponse(Guid Id, string Key, string Name, Template Template, bool HasPreview);

public sealed record SettingFieldResponse(
    string Key,
    string Label,
    string Type,
    bool Required,
    JsonElement? Default,
    IReadOnlyList<string>? Options,
    double? Min,
    double? Max);

public sealed record AppSourceResponse(SourceType Type, string OriginalFileName, DateTimeOffset ImportedAt);

public sealed record UsedInResponse(Guid DayPlanId, string DayPlanName, Guid BlockId, Guid SlideId, string ViewKey);

public sealed record UpdateAppSettingsRequest(JsonElement Settings);

public sealed record UpdateAppSecretsRequest(IReadOnlyDictionary<string, string?> Secrets);

public sealed record AppSecretsResponse(IReadOnlyDictionary<string, string> Secrets);

public sealed record ShowcaseItemResponse(Guid AppId, Guid ViewId);
