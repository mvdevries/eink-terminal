using EinkTerminal.Application.Options;

namespace EinkTerminal.Application.Features.Devices;

public static class DeviceImageUrl
{
    public static string For(EinkTerminalOptions options, string filename) =>
        new Uri(new Uri(options.EffectivePublicBaseUrl, UriKind.Absolute), $"/api/images/{Uri.EscapeDataString(filename)}").ToString();
}
