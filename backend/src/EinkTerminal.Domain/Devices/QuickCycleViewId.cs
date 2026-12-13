namespace EinkTerminal.Domain.Devices;

public readonly record struct QuickCycleViewId(Guid Value)
{
    public static QuickCycleViewId New() => new(Guid.CreateVersion7());
}
