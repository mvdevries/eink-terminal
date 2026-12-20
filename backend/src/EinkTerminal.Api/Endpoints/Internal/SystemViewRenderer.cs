namespace EinkTerminal.Api.Endpoints.Internal;

public static class SystemViewRenderer
{
    private const int ReasonLineWidth = 34;
    private const int ReasonMaxLines = 2;
    private const int MaxStepLinkLength = 20;
    private const string PairingPath = "/devices";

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

    public static string Pending(string? publicBaseUrl, SystemViewTexts texts)
    {
        var link = PairingLink(publicBaseUrl);
        var screen = new SystemMessageScreen(
            SystemMessageIcon.Plug,
            [texts.PendingHeading],
            [texts.PendingBody],
            [SystemViewTexts.Format(texts.PendingOpen, SystemViewText.Shorten(HostOf(link), MaxStepLinkLength)), texts.PendingChoose],
            link);

        return Page(texts.PendingTitle, texts, screen.Draw());
    }

    public static string Error(string? reason, SystemViewTexts texts)
    {
        var text = string.IsNullOrWhiteSpace(reason) ? texts.ErrorDefaultReason : reason;
        var screen = new SystemMessageScreen(
            SystemMessageIcon.Warning,
            texts.ErrorHeading,
            SystemViewText.Wrap(text, ReasonLineWidth, ReasonMaxLines),
            texts.ErrorSteps,
            texts.ErrorFooter);

        return Page(texts.ErrorTitle, texts, screen.Draw());
    }

    public static string Sleeping(string? from, string? until, string? now, string? night, string? next, SystemViewTexts texts) =>
        Page(texts.SleepingTitle, texts, SleepingScreen.Draw(SleepingView.Parse(from, until, now, night, next, texts)));

    public static string NothingScheduled(int apps, SystemViewTexts texts)
    {
        var screen = apps <= 0
            ? new SystemMessageScreen(
                SystemMessageIcon.Question,
                [texts.NothingScheduledTitle],
                [texts.NoAppInstalled],
                texts.NoAppSteps,
                texts.NoAppFooter)
            : new SystemMessageScreen(
                SystemMessageIcon.Calendar,
                [texts.NothingScheduledTitle],
                [ReadyApps(apps, texts), texts.NoBlockInPlanning],
                texts.PlanningSteps,
                texts.PlanningFooter);

        return Page(texts.NothingScheduledTitle, texts, screen.Draw());
    }

    private static string ReadyApps(int apps, SystemViewTexts texts) =>
        apps == 1 ? texts.OneAppReady : SystemViewTexts.Format(texts.AppsReady, apps);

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

    private static string Page(string title, SystemViewTexts texts, string svg) =>
        $"<!DOCTYPE html><html lang=\"{texts.HtmlLanguage}\"><head><meta charset=\"utf-8\">" +
        "<meta name=\"viewport\" content=\"width=800, height=480\">" +
        $"<title>{SystemViewCanvas.Escape(title)}</title><style>{Css}</style></head>" +
        $"<body><div class=\"frame\"><div class=\"inner\">{svg}</div></div></body></html>";
}
