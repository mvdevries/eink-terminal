using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Scheduling;

public sealed record DayPlanSummary(DayPlanId Id, string Name, IReadOnlyList<DayOfWeek> UsedOn);
