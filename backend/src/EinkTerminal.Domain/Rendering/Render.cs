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

    public void ExtendExpiry(DateTimeOffset expiresAt)
    {
        if (expiresAt > ExpiresAt)
        {
            ExpiresAt = expiresAt;
        }
    }

    public static Render Succeeded(
        ViewId? viewId,
        SlideViewId? slideViewId,
        int width,
        int height,
        string imagePath,
        string contentHash,
        string filename,
        int durationMs,
        DateTimeOffset expiresAt) =>
        new()
        {
            Id = RenderId.New(),
            ViewId = viewId,
            SlideViewId = slideViewId,
            Width = width,
            Height = height,
            ImagePath = imagePath,
            ContentHash = contentHash,
            Filename = filename,
            DurationMs = durationMs,
            Status = RenderStatus.Ok,
            Error = null,
            ExpiresAt = expiresAt,
        };

    public static Render Failed(
        ViewId? viewId,
        SlideViewId? slideViewId,
        int width,
        int height,
        string error,
        int durationMs,
        DateTimeOffset expiresAt) =>
        new()
        {
            Id = RenderId.New(),
            ViewId = viewId,
            SlideViewId = slideViewId,
            Width = width,
            Height = height,
            ImagePath = null,
            ContentHash = string.Empty,
            Filename = string.Empty,
            DurationMs = durationMs,
            Status = RenderStatus.Failed,
            Error = error,
            ExpiresAt = expiresAt,
        };
}
