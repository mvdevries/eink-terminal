using EinkTerminal.Application.Options;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Application.Features.Platform;

public sealed class ServerTimeZone(IOptions<EinkTerminalOptions> options)
{
    public TimeZoneInfo Zone { get; } = Resolve(options.Value.TimeZone);

    public string Id => Zone.Id;

    public DateTimeOffset ToLocal(DateTimeOffset moment) => TimeZoneInfo.ConvertTime(moment, Zone);

    public static TimeZoneInfo Resolve(string? configuredTimeZone) =>
        string.IsNullOrWhiteSpace(configuredTimeZone)
            ? TimeZoneInfo.Local
            : SettingsTimeZone.Find(configuredTimeZone);
}
