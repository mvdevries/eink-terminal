using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record RenderQuery(RenderStatus? Status, string? Cursor, int Take, AppId? AppId = null);

public sealed record RenderPage(IReadOnlyList<Render> Items, string? NextCursor);

public sealed record RenderDetail(Render Render, RenderId? PreviousId, RenderId? NextId);

public sealed record RenderImageContent(byte[] Bytes, string Filename);
