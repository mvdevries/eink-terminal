using EinkTerminal.Application.Features.QuickCycles;

namespace EinkTerminal.Api.Contracts.Devices;

public sealed record QuickCycleResponse(bool Enabled, IReadOnlyList<Guid> ViewIds, int TimeoutSeconds);

public sealed record UpdateQuickCycleRequest(bool Enabled, IReadOnlyList<Guid>? ViewIds, int TimeoutSeconds);

public static class QuickCycleMappings
{
    public static QuickCycleResponse ToResponse(this QuickCycleSettings settings) =>
        new(settings.Enabled, settings.ViewIds, settings.TimeoutSeconds);

    public static QuickCycleSettings ToSettings(this UpdateQuickCycleRequest request) =>
        new(request.Enabled, request.ViewIds ?? [], request.TimeoutSeconds);
}
