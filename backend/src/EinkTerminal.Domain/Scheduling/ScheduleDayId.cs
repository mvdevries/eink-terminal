namespace EinkTerminal.Domain.Scheduling;

public readonly record struct ScheduleDayId(Guid Value)
{
    public static ScheduleDayId New() => new(Guid.CreateVersion7());
}
