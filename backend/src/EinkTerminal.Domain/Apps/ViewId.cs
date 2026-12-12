namespace EinkTerminal.Domain.Apps;

public readonly record struct ViewId(Guid Value)
{
    public static ViewId New() => new(Guid.CreateVersion7());
}
