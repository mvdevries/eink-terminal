using System.Globalization;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.Features.Rendering;

public static class RenderContentKey
{
    public static string For(ViewId viewId, string settingsHash, int width, int height) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"{viewId.Value:N}|{settingsHash}|{width}x{height}");
}
