using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Features.Rendering;

public static class RenderErrors
{
    public static readonly Error SystemViewUnavailable =
        Error.Invalid("render.system_view_unavailable", "The system view could not be rendered.");

    public static readonly Error ViewNotFound =
        Error.NotFound("render.view_not_found", "The view was not found.");

    public static readonly Error ViewUnavailable =
        Error.Invalid("render.view_unavailable", "The view could not be rendered.");
}
