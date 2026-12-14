using static EinkTerminal.Api.Endpoints.Internal.SystemViewCanvas;

namespace EinkTerminal.Api.Endpoints.Internal;

internal enum SystemMessageIcon
{
    Question,
    Calendar,
    Plug,
    Warning
}

internal sealed record SystemMessageScreen(
    SystemMessageIcon Icon,
    IReadOnlyList<string> Title,
    IReadOnlyList<string> Sub,
    IReadOnlyList<string> Steps,
    string Foot)
{
    private const double CenterX = 200;
    private const double BoxX = CenterX - 80;
    private const double BoxY = 176;
    private const double BoxWidth = 160;
    private const double BoxHeight = 104;
    private const double TextX = 408;
    private const int StepWrapWidth = 32;
    private const int FootMaxCharacters = 36;
    private const double StepLineHeight = 25;

    public string Draw()
    {
        var canvas = new SystemViewCanvas();
        DrawRobot(canvas);
        DrawIcon(canvas);
        DrawTexts(canvas);
        return canvas.ToSvg();
    }

    private static void DrawRobot(SystemViewCanvas canvas)
    {
        var bottom = BoxY + BoxHeight;
        foreach (var (from, to) in new[] { (BoxX + 22, BoxX + 50), (BoxX + BoxWidth - 50, BoxX + BoxWidth - 22) })
        {
            canvas.Path(
                $"M{Num(from)} {Num(bottom)}V{Num(bottom + 14)}Q{Num(from)} {Num(bottom + 18)} {Num(from + 6)} {Num(bottom + 18)}" +
                $"H{Num(to - 6)}Q{Num(to)} {Num(bottom + 18)} {Num(to)} {Num(bottom + 14)}V{Num(bottom)}",
                White, Black, 4);
        }

        canvas.Path(RoundedRect(BoxX, BoxY, BoxWidth, BoxHeight, 18), White, Black, 5);
        canvas.Path(RoundedRect(BoxX + 9, BoxY + 9, BoxWidth - 18, BoxHeight - 18, 10), None, Black, 2);
    }

    private void DrawFace(SystemViewCanvas canvas)
    {
        var eyeY = BoxY + 46;
        var warning = Icon == SystemMessageIcon.Warning;

        foreach (var dx in new[] { -30, 30 })
        {
            var x = CenterX + dx;
            if (warning)
            {
                canvas.Path($"M{Num(x - 9)} {Num(eyeY - 9)}L{Num(x + 9)} {Num(eyeY + 9)}M{Num(x + 9)} {Num(eyeY - 9)}L{Num(x - 9)} {Num(eyeY + 9)}", None, Black, 4);
            }
            else
            {
                canvas.Path(Circle(x, eyeY, 10), White, Black, 3);
                canvas.Fill(Circle(x + 5, eyeY - 3, 4.5), Black);
            }
        }

        var mouth = warning
            ? $"M{Num(CenterX - 9)} {Num(eyeY + 30)}H{Num(CenterX + 9)}"
            : $"M{Num(CenterX - 7)} {Num(eyeY + 31)}Q{Num(CenterX)} {Num(eyeY + 25)} {Num(CenterX + 7)} {Num(eyeY + 31)}";
        canvas.Path(mouth, None, Black, 3);
    }

    private void DrawIcon(SystemViewCanvas canvas)
    {
        DrawFace(canvas);

        var x = BoxX + BoxWidth + 52;
        var y = BoxY - 24;

        switch (Icon)
        {
            case SystemMessageIcon.Question:
                DrawQuestion(canvas, x, y);
                break;
            case SystemMessageIcon.Calendar:
                DrawCalendar(canvas, x, y);
                break;
            case SystemMessageIcon.Plug:
                DrawPlug(canvas, x, y);
                break;
            default:
                DrawWarning(canvas, x, y);
                break;
        }
    }

    private static void DrawQuestion(SystemViewCanvas canvas, double x, double y)
    {
        canvas.Label(x, y + 22, "middle", 64, 800, Black, "?");
        canvas.Fill(Circle(BoxX + BoxWidth + 22, BoxY + 10, 3), Black);
        canvas.Path(Circle(BoxX + BoxWidth + 34, BoxY - 2, 5), None, Black, 3);
    }

    private static void DrawCalendar(SystemViewCanvas canvas, double x, double y)
    {
        canvas.Path(RoundedRect(x - 38, y - 34, 76, 68, 9), White, Black, 4);
        canvas.Path($"M{Num(x - 38)} {Num(y - 14)}H{Num(x + 38)}", None, Black, 4);
        canvas.Path($"M{Num(x - 18)} {Num(y - 42)}V{Num(y - 28)}M{Num(x + 18)} {Num(y - 42)}V{Num(y - 28)}", None, Black, 4);

        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                canvas.Path(RoundedRect(x - 28 + column * 21, y - 4 + row * 18, 14, 11, 3), None, Soft, 2, "3 3");
            }
        }
    }

    private static void DrawPlug(SystemViewCanvas canvas, double x, double y)
    {
        canvas.Path(RoundedRect(x - 22, y - 10, 44, 38, 8), White, Black, 4);
        canvas.Path($"M{Num(x - 11)} {Num(y - 10)}V{Num(y - 28)}M{Num(x + 11)} {Num(y - 10)}V{Num(y - 28)}", None, Black, 6);
        canvas.Path($"M{Num(x)} {Num(y + 28)}V{Num(y + 40)}Q{Num(x)} {Num(y + 50)} {Num(x - 10)} {Num(y + 50)}H{Num(x - 40)}", None, Black, 4);
        canvas.Path($"M{Num(x - 40)} {Num(y + 50)}L{Num(BoxX + BoxWidth + 2)} {Num(BoxY + 60)}", None, Soft, 3, "5 5");
    }

    private static void DrawWarning(SystemViewCanvas canvas, double x, double y)
    {
        canvas.Path($"M{Num(x)} {Num(y - 38)}L{Num(x + 40)} {Num(y + 30)}H{Num(x - 40)}z", White, Black, 5);
        canvas.Path($"M{Num(x)} {Num(y - 12)}V{Num(y + 6)}", None, Black, 6);
        canvas.Fill(Circle(x, y + 19, 3.5), Black);
    }

    private void DrawTexts(SystemViewCanvas canvas)
    {
        for (var i = 0; i < Title.Count; i++)
        {
            canvas.Label(TextX, 150 + i * 38, "start", 32, 800, Black, Title[i]);
        }

        var subY = 150 + (Title.Count - 1) * 38 + 30;
        for (var i = 0; i < Sub.Count; i++)
        {
            canvas.Label(TextX, subY + i * 22, "start", 16, 700, Soft, Sub[i]);
        }

        double y = subY + Sub.Count * 22 + 28;
        for (var i = 0; i < Steps.Count; i++)
        {
            y += DrawStep(canvas, i, y);
        }

        canvas.Path($"M{Num(TextX)} 410H{Num(TextX + 330)}", None, Soft, 2);
        canvas.Label(TextX, 438, "start", 15, 800, Soft, SystemViewText.Shorten(Foot, FootMaxCharacters), mono: true);
    }

    private double DrawStep(SystemViewCanvas canvas, int index, double y)
    {
        var first = index == 0;
        canvas.Path(Circle(TextX + 15, y, 15), first ? Black : White, Black, 3);
        canvas.Label(TextX + 15, y + 7, "middle", 19, 800, first ? White : Black, (index + 1).ToString());

        var lines = SystemViewText.Wrap(Steps[index], StepWrapWidth, 2);
        for (var line = 0; line < lines.Count; line++)
        {
            canvas.Label(TextX + 42, y + 7 + line * 25, "start", 21, 800, Black, lines[line]);
        }

        return 48 + (lines.Count - 1) * StepLineHeight;
    }
}
