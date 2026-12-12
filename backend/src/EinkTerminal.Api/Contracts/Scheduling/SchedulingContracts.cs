using System.Text.Json;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Api.Contracts.Scheduling;

public sealed record ScheduleResponse(Guid Id, Guid DeviceId, IReadOnlyList<ScheduleDayResponse> Days);

public sealed record ScheduleDayResponse(DayOfWeek Weekday, Guid DayPlanId);

public sealed record SetScheduleDaysRequest(IReadOnlyList<ScheduleDayRequest> Days);

public sealed record ScheduleDayRequest(DayOfWeek Weekday, Guid DayPlanId);

public sealed record DayPlanSummaryResponse(Guid Id, string Name, IReadOnlyList<DayOfWeek> UsedOn);

public sealed record DayPlanResponse(Guid Id, string Name, IReadOnlyList<BlockResponse> Blocks);

public sealed record CreateDayPlanRequest(string Name);

public sealed record RenameDayPlanRequest(string Name);

public sealed record BlockRequest(TimeOnly Start, TimeOnly End, int IntervalSeconds, Rotation Rotation);

public sealed record BlockResponse(
    Guid Id,
    TimeOnly Start,
    TimeOnly End,
    int IntervalSeconds,
    int Order,
    Rotation Rotation,
    IReadOnlyList<SlideResponse> Slides);

public sealed record SlideRequest(Layout Layout, IReadOnlyList<SlideViewRequest> Views);

public sealed record SlideViewRequest(ViewPosition Position, Guid ViewId, JsonElement? Settings);

public sealed record SlideResponse(Guid Id, int Order, Layout Layout, IReadOnlyList<SlideViewResponse> Views);

public sealed record SlideViewResponse(Guid Id, ViewPosition Position, Guid ViewId, JsonElement? Settings);

public sealed record ReorderRequest(IReadOnlyList<Guid> Ids);
