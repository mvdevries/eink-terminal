using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record RenderQuery(RenderStatus? Status, string? Cursor, int Take, AppId? AppId = null);

public sealed record RenderPage(IReadOnlyList<Render> Items, string? NextCursor, IReadOnlyDictionary<ViewId, RenderViewLabel> Labels);

public sealed record RenderNeighbour(RenderId Id, DateTimeOffset CreatedAt);

public sealed record RenderDetail(
    Render Render,
    RenderNeighbour? Previous,
    RenderNeighbour? Next,
    RenderViewLabel? View,
    RenderPlacementLabel? Placement);

public sealed record RenderImageContent(byte[] Bytes, string Filename);
