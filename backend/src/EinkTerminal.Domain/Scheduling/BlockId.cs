namespace EinkTerminal.Domain.Scheduling;

public readonly record struct BlockId(Guid Value)
{
    public static BlockId New() => new(Guid.CreateVersion7());
}
