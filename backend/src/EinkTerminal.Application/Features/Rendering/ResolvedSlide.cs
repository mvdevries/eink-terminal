using System.Text.Json;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record SlidePlacement(
    SlideViewId SlideViewId,
    ViewPosition Position,
    ViewId ViewId,
    AppId AppId,
    string Slug,
    string Entry,
    JsonDocument EffectiveSettings,
    int Width,
    int Height);

public sealed record ResolvedSlide(SlideId SlideId, Layout Layout, IReadOnlyList<SlidePlacement> Placements);
