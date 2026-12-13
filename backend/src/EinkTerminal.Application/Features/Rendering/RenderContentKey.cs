using System.Globalization;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.Features.Rendering;

public static class RenderContentKey
{
    public static string For(ViewId viewId, string settingsHash, int width, int height) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"{viewId.Value:N}|{settingsHash}|{width}x{height}|e{RenderEncoding.Version}");

    public static string ForComposite(IReadOnlyList<RenderContentPart> parts, int width, int height)
    {
        var panes = string.Join('+', parts.Select(part => For(part.ViewId, part.SettingsHash, part.Width, part.Height)));
        return string.Create(CultureInfo.InvariantCulture, $"{panes}|{width}x{height}");
    }
}

public readonly record struct RenderContentPart(ViewId ViewId, string SettingsHash, int Width, int Height);
