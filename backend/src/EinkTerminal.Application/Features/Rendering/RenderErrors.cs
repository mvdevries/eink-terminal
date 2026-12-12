using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Features.Rendering;

public static class RenderErrors
{
    public static readonly Error SystemViewUnavailable =
        Error.Invalid("render.system_view_unavailable", "The system view could not be rendered.");
}
