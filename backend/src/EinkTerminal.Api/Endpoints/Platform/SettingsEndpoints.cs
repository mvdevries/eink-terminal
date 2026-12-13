using EinkTerminal.Api.Contracts.Platform;
using EinkTerminal.Api.Extensions;
using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Application.Options;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Api.Endpoints.Platform;

public sealed class SettingsEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Settings");
        group.MapGet("settings", GetAsync)
            .WithName("GetSettings").Produces<SettingsResponse>();
        group.MapPut("settings", UpdateAsync)
            .WithName("UpdateSettings").Produces<SettingsResponse>();
    }

    private static async Task<IResult> GetAsync(
        ManageSystemSettings settings,
        IOptions<EinkTerminalOptions> options,
        CancellationToken cancellationToken)
    {
        var current = await settings.GetAsync(cancellationToken);
        return Results.Ok(current.ToResponse(options.Value.EffectivePublicBaseUrl));
    }

    private static async Task<IResult> UpdateAsync(
        UpdateSettingsRequest request,
        ManageSystemSettings settings,
        IOptions<EinkTerminalOptions> options,
        CancellationToken cancellationToken)
    {
        var result = await settings.UpdateAsync(
            request.RefreshMinSeconds,
            request.RefreshMaxSeconds,
            request.RetentionDays,
            request.IdleMessage,
            request.TimeZone,
            cancellationToken);

        return result.IsSuccess
            ? Results.Ok(result.Value.ToResponse(options.Value.EffectivePublicBaseUrl))
            : result.Error.ToProblem();
    }
}
