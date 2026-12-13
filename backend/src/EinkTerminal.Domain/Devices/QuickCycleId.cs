namespace EinkTerminal.Domain.Devices;

public readonly record struct QuickCycleId(Guid Value)
{
    public static QuickCycleId New() => new(Guid.CreateVersion7());
}
