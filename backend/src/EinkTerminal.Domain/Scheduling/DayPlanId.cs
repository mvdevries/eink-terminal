namespace EinkTerminal.Domain.Scheduling;

public readonly record struct DayPlanId(Guid Value)
{
    public static DayPlanId New() => new(Guid.CreateVersion7());
}
