using System.Text;

namespace EinkTerminal.Application.Features.Rendering;

public static class AppViewHtml
{
    public static string Inject(string document, string settingsPayloadJson)
    {
        var script = BuildScript(settingsPayloadJson);
        var contentStart = HeadContentStart(document);
        return contentStart >= 0 ? document.Insert(contentStart, script) : script + document;
    }

    private static string BuildScript(string settingsPayloadJson)
    {
        var payload = EscapeForScript(settingsPayloadJson);
        return new StringBuilder()
            .Append("<script>(function(){var payload=")
            .Append(payload)
            .Append(";window.settings=payload.settings;window.data=payload.data;")
            .Append("if(payload.deviceState){window.deviceState=payload.deviceState;}})();</script>")
            .ToString();
    }

    private static string EscapeForScript(string value) => value
        .Replace("<", "\\u003c")
        .Replace(">", "\\u003e")
        .Replace("&", "\\u0026");

    private static int HeadContentStart(string document)
    {
        var position = ContentStartAfterTag(document, "head");
        return position >= 0 ? position : ContentStartAfterTag(document, "html");
    }

    private static int ContentStartAfterTag(string document, string name)
    {
        var tagStart = FindOpeningTag(document, name);
        if (tagStart < 0)
        {
            return -1;
        }

        var close = document.IndexOf('>', tagStart);
        return close < 0 ? -1 : close + 1;
    }

    private static int FindOpeningTag(string document, string name)
    {
        for (var index = 0; index < document.Length; index++)
        {
            if (document[index] != '<')
            {
                continue;
            }

            var nameStart = index + 1;
            if (!MatchesName(document, nameStart, name))
            {
                continue;
            }

            var after = nameStart + name.Length;
            if (after < document.Length && IsTagBoundary(document[after]))
            {
                return index;
            }
        }

        return -1;
    }

    private static bool IsTagBoundary(char value) =>
        value == '>' || value == '/' || char.IsWhiteSpace(value);

    private static bool MatchesName(string document, int start, string name)
    {
        if (start + name.Length > document.Length)
        {
            return false;
        }

        for (var offset = 0; offset < name.Length; offset++)
        {
            if (char.ToLowerInvariant(document[start + offset]) != name[offset])
            {
                return false;
            }
        }

        return true;
    }
}
