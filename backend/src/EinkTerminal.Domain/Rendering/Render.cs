using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Domain.Rendering;

public sealed class Render : AggregateRoot<RenderId>
{
    private Render()
    {
    }

    public ViewId? ViewId { get; private set; }

    public SlideViewId? SlideViewId { get; private set; }

    public int Width { get; private set; }

    public int Height { get; private set; }

    public string? ImagePath { get; private set; }

    public string ContentHash { get; private set; } = string.Empty;

    public string Filename { get; private set; } = string.Empty;

    public int DurationMs { get; private set; }

    public RenderStatus Status { get; private set; }

    public string? Error { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }
}
