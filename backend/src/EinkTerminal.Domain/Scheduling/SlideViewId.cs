namespace EinkTerminal.Domain.Scheduling;

public readonly record struct SlideViewId(Guid Value)
{
    public static SlideViewId New() => new(Guid.CreateVersion7());
}
