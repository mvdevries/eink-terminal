using System.Globalization;
using System.Text;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public static class SlideCompositionHtml
{
    public const int FullWidth = 800;
    public const int FullHeight = 480;
    public const int HalfWidth = 400;

    public static string Build(CompositionModel model)
    {
        var ordered = model.Views.OrderBy(view => view.Position).ToList();
        var paneWidth = model.Layout == Layout.Split ? HalfWidth : FullWidth;

        var builder = new StringBuilder();
        builder.Append("<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\">");
        builder.Append("<meta name=\"viewport\" content=\"width=800, height=480\">");
        builder.Append("<style>html,body{margin:0;padding:0;width:800px;height:480px;background:#fff;overflow:hidden}");
        builder.Append(".eink-stage{display:flex;width:800px;height:480px}");
        builder.Append(".eink-pane{height:480px;border:0;overflow:hidden}</style></head><body>");
        builder.Append("<div class=\"eink-stage\">");

        foreach (var view in ordered)
        {
            builder.Append("<iframe class=\"eink-pane\" width=\"")
                .Append(paneWidth.ToString(CultureInfo.InvariantCulture))
                .Append("\" height=\"")
                .Append(FullHeight.ToString(CultureInfo.InvariantCulture))
                .Append("\" src=\"")
                .Append(EscapeAttribute(view.EntryUrl.ToString()))
                .Append("\"></iframe>");
        }

        builder.Append("</div>");

        foreach (var view in ordered)
        {
            builder.Append("<script type=\"application/json\" data-position=\"")
                .Append(view.Position.ToString().ToLowerInvariant())
                .Append("\">")
                .Append(EscapeJson(view.SettingsJson))
                .Append("</script>");
        }

        builder.Append("</body></html>");
        return builder.ToString();
    }

    private static string EscapeAttribute(string value) => value
        .Replace("&", "&amp;")
        .Replace("\"", "&quot;")
        .Replace("<", "&lt;")
        .Replace(">", "&gt;");

    private static string EscapeJson(string value) => value
        .Replace("<", "\\u003c")
        .Replace(">", "\\u003e")
        .Replace("&", "\\u0026");
}
