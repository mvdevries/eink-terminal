using static EinkTerminal.Api.Endpoints.Internal.SystemViewCanvas;

namespace EinkTerminal.Api.Endpoints.Internal;

internal static class SleepingScreen
{
    private const double CenterX = 398;
    private const double BoxX = 318;
    private const double BoxY = 150;
    private const double BoxWidth = 160;
    private const double BoxHeight = 104;
    private const double BarWidth = 140;
    private const double BarY = 354;
    private const double MinimumFill = 12;

    public static string Draw(SleepingView view)
    {
        var canvas = new SystemViewCanvas();
        DrawFeet(canvas);
        canvas.Path(RoundedRect(BoxX, BoxY, BoxWidth, BoxHeight, 18), White, Black, 5);
        canvas.Path(RoundedRect(BoxX + 9, BoxY + 9, BoxWidth - 18, BoxHeight - 18, 10), None, Black, 2);
        DrawFace(canvas);
        DrawBlanket(canvas);
        DrawNightCap(canvas);
        DrawSnoring(canvas);

        if (view.Night)
        {
            DrawNightSky(canvas);
        }

        DrawProgress(canvas, view);
        canvas.Label(CenterX, 412, "middle", 24, 800, Black, view.MainText);
        canvas.Label(CenterX, 440, "middle", 14, 700, Soft, view.SubText);
        return canvas.ToSvg();
    }

    private static void DrawFeet(SystemViewCanvas canvas)
    {
        var bottom = BoxY + BoxHeight;
        foreach (var (from, to) in new[] { (BoxX + 22, BoxX + 50), (BoxX + BoxWidth - 50, BoxX + BoxWidth - 22) })
        {
            canvas.Path(
                $"M{Num(from)} {Num(bottom)}V{Num(bottom + 14)}Q{Num(from)} {Num(bottom + 18)} {Num(from + 6)} {Num(bottom + 18)}" +
                $"H{Num(to - 6)}Q{Num(to)} {Num(bottom + 18)} {Num(to)} {Num(bottom + 14)}V{Num(bottom)}",
                White, Black, 4);
        }
    }

    private static void DrawFace(SystemViewCanvas canvas)
    {
        var eyeY = BoxY + 46;
        foreach (var dx in new[] { -30, 30 })
        {
            var x = CenterX + dx;
            canvas.Path($"M{Num(x - 15)} {Num(eyeY - 3)}Q{Num(x)} {Num(eyeY + 13)} {Num(x + 15)} {Num(eyeY - 3)}", None, Black, 3.5);
            canvas.Path(
                $"M{Num(x - 10)} {Num(eyeY + 5)}L{Num(x - 14)} {Num(eyeY + 10)}M{Num(x)} {Num(eyeY + 8)}V{Num(eyeY + 14)}M{Num(x + 10)} {Num(eyeY + 5)}L{Num(x + 14)} {Num(eyeY + 10)}",
                None, Black, 2);
        }

        canvas.Path($"M{Num(CenterX - 6)} {Num(eyeY + 28)}Q{Num(CenterX)} {Num(eyeY + 36)} {Num(CenterX + 6)} {Num(eyeY + 28)}", None, Black, 3);
    }

    private static void DrawBlanket(SystemViewCanvas canvas)
    {
        var bottom = BoxY + BoxHeight;
        canvas.Path(
            $"M{Num(BoxX - 24)} {Num(bottom - 20)}Q{Num(BoxX + 20)} {Num(bottom - 34)} {Num(BoxX + 60)} {Num(bottom - 20)}" +
            $"T{Num(CenterX + 20)} {Num(bottom - 18)}T{Num(BoxX + BoxWidth + 24)} {Num(bottom - 22)}V{Num(bottom + 36)}H{Num(BoxX - 24)}z",
            Hatch, Black, 4);
        canvas.Path($"M{Num(BoxX - 24)} {Num(bottom + 36)}H{Num(BoxX + BoxWidth + 24)}", None, Black, 4);
    }

    private static void DrawNightCap(SystemViewCanvas canvas)
    {
        canvas.Path(
            $"M{Num(BoxX + 4)} {Num(BoxY + 2)}Q{Num(BoxX + 4)} {Num(BoxY - 50)} {Num(BoxX + 58)} {Num(BoxY - 54)}" +
            $"Q{Num(BoxX + 112)} {Num(BoxY - 50)} {Num(BoxX + 112)} {Num(BoxY + 2)}z",
            White, Black, 4);
        canvas.Path(RoundedRect(BoxX - 4, BoxY - 10, 124, 18, 9), Hatch, Black, 4);
        canvas.Path(Circle(BoxX + 58, BoxY - 64, 10), White, Black, 4);
    }

    private static void DrawSnoring(SystemViewCanvas canvas)
    {
        foreach (var (x, y, size) in new[]
        {
            (BoxX + BoxWidth + 22, BoxY - 10, 20),
            (BoxX + BoxWidth + 40, BoxY - 40, 28),
            (BoxX + BoxWidth + 66, BoxY - 76, 38)
        })
        {
            canvas.Label(x, y, "middle", size, 800, Black, "z");
        }
    }

    private static void DrawNightSky(SystemViewCanvas canvas)
    {
        DrawMoon(canvas);

        foreach (var (x, y, radius) in new[]
        {
            (96, 190, 9), (232, 78, 7), (610, 120, 10), (676, 214, 7),
            (650, 60, 6), (120, 300, 6), (690, 316, 9), (86, 96, 5)
        })
        {
            canvas.Fill(Spark(x, y, radius), Black);
        }
    }

    private static void DrawMoon(SystemViewCanvas canvas)
    {
        const double moonX = 150;
        const double moonY = 118;
        const double outer = 26;
        const double inner = 22;
        const double offsetX = 14;
        const double offsetY = -8;

        var distance = Math.Sqrt(offsetX * offsetX + offsetY * offsetY);
        var unitX = offsetX / distance;
        var unitY = offsetY / distance;
        var along = (outer * outer - inner * inner + distance * distance) / (2 * distance);
        var height = Math.Sqrt(outer * outer - along * along);
        var startX = moonX + along * unitX - height * unitY;
        var startY = moonY + along * unitY + height * unitX;
        var endX = moonX + along * unitX + height * unitY;
        var endY = moonY + along * unitY - height * unitX;

        canvas.Path(
            $"M{Num(startX)} {Num(startY)}A{Num(outer)} {Num(outer)} 0 1 1 {Num(endX)} {Num(endY)}A{Num(inner)} {Num(inner)} 0 0 0 {Num(startX)} {Num(startY)}z",
            White, Black, 4);
    }

    private static void DrawProgress(SystemViewCanvas canvas, SleepingView view)
    {
        var left = CenterX - BarWidth / 2;
        canvas.Path(RoundedRect(left, BarY, BarWidth, 12, 6), White, Black, 2.5);
        canvas.Fill(RoundedRect(left, BarY, Math.Max(MinimumFill, BarWidth * view.Progress()), 12, 6), Black);

        if (view.From is not null)
        {
            canvas.Label(left - 10, BarY + 11, "end", 13, 800, Soft, SleepingView.Format(view.From), mono: true);
        }

        if (view.Until is not null)
        {
            canvas.Label(left + BarWidth + 10, BarY + 11, "start", 13, 800, Soft, SleepingView.Format(view.Until), mono: true);
        }
    }
}
