using System.Text;
using System.Text.Encodings.Web;

namespace EinkTerminal.Api.Endpoints.Internal;

public static class SystemViewRenderer
{
    private const string Css =
        "*{margin:0;padding:0;box-sizing:border-box}" +
        "html,body{width:800px;height:480px}" +
        "body{background:#fff;color:#000;font-family:'IBM Plex Sans',system-ui,sans-serif;display:flex;align-items:center;justify-content:center}" +
        ".view{width:800px;height:480px;padding:64px;border:2px solid #000;display:flex;flex-direction:column;align-items:center;justify-content:center;text-align:center;gap:24px}" +
        ".eyebrow{font-family:'IBM Plex Mono',monospace;font-size:16px;letter-spacing:.08em;text-transform:uppercase;color:#555}" +
        "h1{font-family:'Newsreader',Georgia,serif;font-weight:500;font-size:48px;line-height:1.1;color:#000}" +
        ".body{font-size:22px;line-height:1.4;max-width:600px;color:#555}" +
        ".detail{font-family:'IBM Plex Mono',monospace;font-size:18px;color:#000;word-break:break-all;max-width:640px}";

    public static string Idle(string message) =>
        Build("Idle", null, message, null, null);

    public static string Pending(string? managementUrl) =>
        Build("Pending", "Pending", "Waiting for approval", "This device has registered and is waiting to be approved in the management console.", managementUrl);

    public static string Error(string? reason) =>
        Build("Error", "Error", "Render failed", "The current slide could not be rendered.", reason);

    private static string Build(string title, string? eyebrow, string heading, string? paragraph, string? detail)
    {
        var builder = new StringBuilder();
        builder.Append("<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\">");
        builder.Append("<meta name=\"viewport\" content=\"width=800, height=480\">");
        builder.Append("<title>").Append(Encode(title)).Append("</title>");
        builder.Append("<style>").Append(Css).Append("</style></head><body>");
        builder.Append("<main class=\"view\">");

        if (!string.IsNullOrWhiteSpace(eyebrow))
        {
            builder.Append("<p class=\"eyebrow\">").Append(Encode(eyebrow)).Append("</p>");
        }

        builder.Append("<h1>").Append(Encode(heading)).Append("</h1>");

        if (!string.IsNullOrWhiteSpace(paragraph))
        {
            builder.Append("<p class=\"body\">").Append(Encode(paragraph)).Append("</p>");
        }

        if (!string.IsNullOrWhiteSpace(detail))
        {
            builder.Append("<p class=\"detail\">").Append(Encode(detail)).Append("</p>");
        }

        builder.Append("</main></body></html>");

        return builder.ToString();
    }

    private static string Encode(string? value) => HtmlEncoder.Default.Encode(value ?? string.Empty);
}
