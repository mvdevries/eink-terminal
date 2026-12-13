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
        string? message,
        SystemSettingsProvider settings,
        IOptions<EinkTerminalOptions> options,
        CancellationToken cancellationToken)
    {
        switch (name)
        {
            case "idle":
                return Html(SystemViewRenderer.Idle(await IdleMessageAsync(message, settings, cancellationToken)));
            case "pending":
                return Html(SystemViewRenderer.Pending(options.Value.EffectivePublicBaseUrl));
            case "error":
                return Html(SystemViewRenderer.Error(reason));
            default:
                return Results.NotFound();
        }
    }

    private static async Task<string> IdleMessageAsync(string? message, SystemSettingsProvider settings, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            return message;
        }

        var current = await settings.GetAsync(cancellationToken);
        return string.IsNullOrWhiteSpace(current?.IdleMessage)
            ? SystemSettings.DefaultIdleMessage
            : current!.IdleMessage;
    }

    private static IResult Html(string content) => Results.Content(content, "text/html", Encoding.UTF8);
}
