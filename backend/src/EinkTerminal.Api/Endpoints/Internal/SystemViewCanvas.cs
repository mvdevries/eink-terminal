using System.Globalization;
using System.Text;

namespace EinkTerminal.Api.Endpoints.Internal;

internal sealed class SystemViewCanvas
{
    public const string Black = "#000";
    public const string White = "#fff";
    public const string Soft = "#555";
    public const string None = "none";
    public const string Hatch = "url(#hatch)";

    private readonly StringBuilder shapes = new();
    private readonly StringBuilder labels = new();

    public static string Num(double value) =>
        (Math.Round(value * 10, MidpointRounding.AwayFromZero) / 10).ToString("0.#", CultureInfo.InvariantCulture);

    public static string RoundedRect(double x, double y, double w, double h, double r) =>
        $"M{Num(x + r)} {Num(y)}H{Num(x + w - r)}Q{Num(x + w)} {Num(y)} {Num(x + w)} {Num(y + r)}" +
        $"V{Num(y + h - r)}Q{Num(x + w)} {Num(y + h)} {Num(x + w - r)} {Num(y + h)}" +
        $"H{Num(x + r)}Q{Num(x)} {Num(y + h)} {Num(x)} {Num(y + h - r)}" +
        $"V{Num(y + r)}Q{Num(x)} {Num(y)} {Num(x + r)} {Num(y)}z";

    public static string Circle(double x, double y, double r) =>
        $"M{Num(x - r)} {Num(y)}a{Num(r)} {Num(r)} 0 1 0 {Num(2 * r)} 0a{Num(r)} {Num(r)} 0 1 0 {Num(-2 * r)} 0z";

    public static string Spark(double x, double y, double r) =>
        $"M{Num(x)} {Num(y - r)}L{Num(x + r * 0.25)} {Num(y - r * 0.25)}L{Num(x + r)} {Num(y)}L{Num(x + r * 0.25)} {Num(y + r * 0.25)}" +
        $"L{Num(x)} {Num(y + r)}L{Num(x - r * 0.25)} {Num(y + r * 0.25)}L{Num(x - r)} {Num(y)}L{Num(x - r * 0.25)} {Num(y - r * 0.25)}z";

    public void Path(string d, string fill, string stroke, double strokeWidth, string? dash = null)
    {
        shapes.Append("<path d=\"").Append(d).Append("\" fill=\"").Append(fill)
            .Append("\" stroke=\"").Append(stroke)
            .Append("\" stroke-width=\"").Append(Num(strokeWidth)).Append('"');

        if (dash is not null)
        {
            shapes.Append(" stroke-dasharray=\"").Append(dash).Append('"');
        }

        shapes.Append(" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>");
    }

    public void Fill(string d, string fill) => Path(d, fill, None, 0);

    public void Label(double x, double y, string anchor, double size, int weight, string fill, string text, bool mono = false)
    {
        labels.Append("<text x=\"").Append(Num(x)).Append("\" y=\"").Append(Num(y))
            .Append("\" text-anchor=\"").Append(anchor)
            .Append("\" font-size=\"").Append(Num(size))
            .Append("\" font-weight=\"").Append(weight)
            .Append("\" fill=\"").Append(fill).Append('"');

        if (mono)
        {
            labels.Append(" class=\"mono\"");
        }

        labels.Append('>').Append(Escape(text)).Append("</text>");
    }

    public string ToSvg() =>
        "<svg width=\"796\" height=\"476\" viewBox=\"0 0 796 476\" aria-hidden=\"true\">" +
        "<defs><pattern id=\"hatch\" width=\"6\" height=\"6\" patternUnits=\"userSpaceOnUse\" patternTransform=\"rotate(45)\">" +
        "<rect width=\"6\" height=\"6\" fill=\"#fff\"/><rect width=\"2\" height=\"6\" fill=\"#000\"/></pattern></defs>" +
        shapes + labels + "</svg>";

    public static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(value.Length);
        foreach (var character in value)
        {
            builder.Append(character switch
            {
                '&' => "&amp;",
                '<' => "&lt;",
                '>' => "&gt;",
                '"' => "&quot;",
                '\'' => "&#39;",
                _ => character.ToString()
            });
        }

        return builder.ToString();
    }
}
