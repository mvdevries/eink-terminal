using System.Globalization;
using System.Text;
using EinkTerminal.Application.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Api.Endpoints.Internal;

public sealed class InternalSystemViewEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapInternal();
        group.MapGet("render/system/{name}", GetSystemView);
    }

    private static IResult GetSystemView(
        string name,
        string? reason,
        [FromQuery(Name = "from")] string? fromTime,
        string? until,
        string? now,
        string? night,
        string? next,
        string? apps,
        IOptions<EinkTerminalOptions> options)
    {
        return name switch
        {
            "pending" => Html(SystemViewRenderer.Pending(options.Value.EffectivePublicBaseUrl)),
            "error" => Html(SystemViewRenderer.Error(reason)),
            "sleeping" => Html(SystemViewRenderer.Sleeping(fromTime, until, now, night, next)),
            "nothing-scheduled" => Html(SystemViewRenderer.NothingScheduled(ParseAppCount(apps))),
            _ => Results.NotFound()
        };
    }

    private static int ParseAppCount(string? apps) =>
        int.TryParse(apps, NumberStyles.None, CultureInfo.InvariantCulture, out var count) ? count : 0;

    private static IResult Html(string content) => Results.Content(content, "text/html", Encoding.UTF8);
}
