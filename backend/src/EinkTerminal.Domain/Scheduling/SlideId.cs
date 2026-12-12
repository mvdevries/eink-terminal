namespace EinkTerminal.Domain.Scheduling;

public readonly record struct SlideId(Guid Value)
{
    public static SlideId New() => new(Guid.CreateVersion7());
}
