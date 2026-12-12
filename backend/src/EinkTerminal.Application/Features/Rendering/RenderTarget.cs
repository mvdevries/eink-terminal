using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record RenderTarget(
    Uri Url,
    string ContentKey,
    string Slug,
    ViewId? ViewId,
    SlideViewId? SlideViewId,
    int Width,
    int Height);
