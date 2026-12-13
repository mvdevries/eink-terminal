using EinkTerminal.Api.Contracts.Devices;
using EinkTerminal.Api.Extensions;
using EinkTerminal.Application.Features.QuickCycles;

namespace EinkTerminal.Api.Endpoints.Devices;

public sealed class QuickCycleEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Devices");
        group.MapGet("devices/{deviceId:guid}/quick-cycle", GetAsync)
            .WithName("GetQuickCycle").Produces<QuickCycleResponse>();
        group.MapPut("devices/{deviceId:guid}/quick-cycle", UpdateAsync)
            .WithName("UpdateQuickCycle").Produces<QuickCycleResponse>();
    }

    private static async Task<IResult> GetAsync(Guid deviceId, ManageQuickCycle quickCycle, CancellationToken cancellationToken)
    {
        var result = await quickCycle.GetAsync(deviceId, cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value.ToResponse()) : result.Error.ToProblem();
    }

    private static async Task<IResult> UpdateAsync(
        Guid deviceId,
        UpdateQuickCycleRequest request,
        ManageQuickCycle quickCycle,
        CancellationToken cancellationToken)
    {
        var result = await quickCycle.UpdateAsync(deviceId, request.ToSettings(), cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value.ToResponse()) : result.Error.ToProblem();
    }
}
