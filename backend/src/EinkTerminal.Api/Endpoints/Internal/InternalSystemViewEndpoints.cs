using System.Text;
using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Application.Options;
using EinkTerminal.Domain.Platform;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Api.Endpoints.Internal;

public sealed class InternalSystemViewEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapInternal();
        group.MapGet("render/system/{name}", GetSystemViewAsync);
    }

    private static async Task<IResult> GetSystemViewAsync(
        string name,
        string? reason,
        SystemSettingsProvider settings,
        IOptions<EinkTerminalOptions> options,
        CancellationToken cancellationToken)
    {
        switch (name)
        {
            case "idle":
                var current = await settings.GetAsync(cancellationToken);
                var message = string.IsNullOrWhiteSpace(current?.IdleMessage)
                    ? SystemSettings.DefaultIdleMessage
                    : current!.IdleMessage;
                return Html(SystemViewRenderer.Idle(message));
            case "pending":
                return Html(SystemViewRenderer.Pending(options.Value.BaseUrl));
            case "error":
                return Html(SystemViewRenderer.Error(reason));
            default:
                return Results.NotFound();
        }
    }

    private static IResult Html(string content) => Results.Content(content, "text/html", Encoding.UTF8);
}
