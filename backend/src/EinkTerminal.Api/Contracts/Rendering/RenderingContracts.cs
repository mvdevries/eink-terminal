using System.Text.Json;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Api.Contracts.Rendering;

public sealed record RenderSummaryResponse(
    Guid Id,
    Guid? ViewId,
    string? AppName,
    string? ViewName,
    RenderStatus Status,
    int DurationMs,
    DateTimeOffset CreatedAt,
    string ContentHash,
    DateTimeOffset LastUsedAt);

public sealed record RenderPageResponse(IReadOnlyList<RenderSummaryResponse> Items, string? NextCursor);

public sealed record RenderResponse(
    Guid Id,
    Guid? ViewId,
    Guid? SlideViewId,
    int Width,
    int Height,
    string ContentHash,
    string Filename,
    int DurationMs,
    RenderStatus Status,
    string? Error,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    Guid? PreviousId,
    Guid? NextId,
    DateTimeOffset? PreviousCreatedAt,
    DateTimeOffset? NextCreatedAt,
    string? AppName,
    string? ViewName,
    string? PlacementDayPlanName,
    string? PlacementStart,
    string? PlacementEnd);

public sealed record OnDemandRenderRequest(Guid? SlideId, Guid? SlideViewId, Guid? ViewId, JsonElement? Settings);
