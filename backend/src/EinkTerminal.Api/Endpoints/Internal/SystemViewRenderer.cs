using System.Globalization;

namespace EinkTerminal.Api.Endpoints.Internal;

public static class SystemViewRenderer
{
    private const int ReasonLineWidth = 34;
    private const int ReasonMaxLines = 2;
    private const int MaxStepLinkLength = 20;
    private const string PairingPath = "/devices";
    private const string DefaultErrorReason = "Er ging iets mis bij het maken van dit scherm.";

    private const string Css =
        "*{margin:0;padding:0;box-sizing:border-box}" +
        "@font-face{font-family:'Inter';src:url('/system-fonts/InterVariable.woff2') format('woff2');font-weight:100 900;font-style:normal}" +
        "html,body{width:800px;height:480px;overflow:hidden;background:#fff}" +
        "body{font-variant-numeric:tabular-nums}" +
        ".frame{position:relative;width:800px;height:480px;background:#fff;color:#000;font-family:'Inter',Helvetica,Arial,sans-serif}" +
        ".inner{position:absolute;left:2px;top:2px;width:796px;height:476px;overflow:hidden}" +
        ".inner svg{position:absolute;left:0;top:0}" +
        "text{font-family:'Inter',Helvetica,Arial,sans-serif}" +
        "text.mono{font-family:'JetBrains Mono',ui-monospace,Menlo,Consolas,'DejaVu Sans Mono',monospace}";

    public static string Pending(string? publicBaseUrl)
    {
        var link = PairingLink(publicBaseUrl);
        var screen = new SystemMessageScreen(
            SystemMessageIcon.Plug,
            ["Nog niet gekoppeld"],
            ["Koppel dit scherm in beheer."],
            [$"Open {SystemViewText.Shorten(HostOf(link), MaxStepLinkLength)}", "Kies Device koppelen"],
            link);

        return Page("Pending", screen.Draw());
    }

    public static string Error(string? reason)
    {
        var text = string.IsNullOrWhiteSpace(reason) ? DefaultErrorReason : reason;
        var screen = new SystemMessageScreen(
            SystemMessageIcon.Warning,
            ["Scherm kon niet", "worden gemaakt"],
            SystemViewText.Wrap(text, ReasonLineWidth, ReasonMaxLines),
            ["Bekijk de renderhistorie", "Controleer de app-instellingen"],
            "Beheer › Renders");

        return Page("Fout", screen.Draw());
    }

    public static string Sleeping(string? from, string? until, string? now, string? night, string? next) =>
        Page("Slaapscherm", SleepingScreen.Draw(SleepingView.Parse(from, until, now, night, next)));

    public static string NothingScheduled(int apps)
    {
        var screen = apps <= 0
            ? new SystemMessageScreen(
                SystemMessageIcon.Question,
                ["Niets ingepland"],
                ["Er is nog geen app geïnstalleerd."],
                ["Installeer een app", "Plan hem in het rooster"],
                "Beheer › Apps")
            : new SystemMessageScreen(
                SystemMessageIcon.Calendar,
                ["Niets ingepland"],
                [ReadyApps(apps), "maar geen enkel blok in het rooster."],
                ["Open het rooster", "Kies een app en een tijd"],
                "Beheer › Rooster");

        return Page("Niets ingepland", screen.Draw());
    }

    private static string ReadyApps(int apps) =>
        apps == 1
            ? "Er staat 1 app klaar,"
            : string.Create(CultureInfo.InvariantCulture, $"Er staan {apps} apps klaar,");

    private static string PairingLink(string? publicBaseUrl) =>
        (publicBaseUrl ?? string.Empty).Trim().TrimEnd('/') + PairingPath;

    private static string HostOf(string url)
    {
        var withoutScheme = WithoutScheme(url);
        var slash = withoutScheme.IndexOf('/');
        return slash < 0 ? withoutScheme : withoutScheme[..slash];
    }

    private static string WithoutScheme(string url)
    {
        var separator = url.IndexOf("://", StringComparison.Ordinal);
        return separator < 0 ? url : url[(separator + 3)..];
    }

    private static string Page(string title, string svg) =>
        "<!DOCTYPE html><html lang=\"nl\"><head><meta charset=\"utf-8\">" +
        "<meta name=\"viewport\" content=\"width=800, height=480\">" +
        $"<title>{SystemViewCanvas.Escape(title)}</title><style>{Css}</style></head>" +
        $"<body><div class=\"frame\"><div class=\"inner\">{svg}</div></div></body></html>";
}
