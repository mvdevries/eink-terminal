using System.Text.Json;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.Features.Apps;

public sealed record AppSummary(
    Guid Id,
    string Slug,
    string Name,
    string Version,
    AppStatus Status,
    string? LastError,
    int ViewCount,
    int UsedInCount,
    IReadOnlyList<Template> Templates);

public sealed record AppDetail(
    Guid Id,
    string Slug,
    string Name,
    string Version,
    AppStatus Status,
    string? LastError,
    IReadOnlyList<AppViewDetail> Views,
    IReadOnlyList<string> Files,
    IReadOnlyList<AppFieldModel> SettingsSchema,
    IReadOnlyList<AppFieldModel> SecretsSchema,
    JsonElement? Settings,
    IReadOnlyList<string> SecretKeysSet,
    AppSourceDetail Source,
    IReadOnlyList<UsedInEntry> UsedIn,
    int? DataTtlSeconds);

public sealed record AppViewDetail(Guid Id, string Key, string Name, Template Template, string? Preview);

public sealed record AppSourceDetail(SourceType Type, string OriginalFileName, DateTimeOffset ImportedAt);

public sealed record UsedInEntry(Guid DayPlanId, string DayPlanName, Guid BlockId, Guid SlideId, string ViewKey);
