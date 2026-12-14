namespace EinkTerminal.Api.Endpoints.Internal;

public static class SystemViewText
{
    private const char Ellipsis = '…';

    public static IReadOnlyList<string> Wrap(string? text, int width, int maxLines)
    {
        var lines = BuildLines(text, width);
        if (lines.Count <= maxLines)
        {
            return lines;
        }

        var kept = lines.Take(maxLines).ToList();
        kept[maxLines - 1] = Truncate(kept[maxLines - 1], width);
        return kept;
    }

    public static string Shorten(string? text, int maxLength)
    {
        var value = text?.Trim() ?? string.Empty;
        return value.Length <= maxLength ? value : Truncate(value, maxLength);
    }

    private static List<string> BuildLines(string? text, int width)
    {
        var lines = new List<string>();
        var words = (text ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        foreach (var chunk in words.SelectMany(word => SplitWord(word, width)))
        {
            if (lines.Count > 0 && lines[^1].Length + 1 + chunk.Length <= width)
            {
                lines[^1] += " " + chunk;
            }
            else
            {
                lines.Add(chunk);
            }
        }

        return lines;
    }

    private static IEnumerable<string> SplitWord(string word, int width)
    {
        for (var start = 0; start < word.Length; start += width)
        {
            yield return word.Substring(start, Math.Min(width, word.Length - start));
        }
    }

    private static string Truncate(string line, int width)
    {
        var cut = line.Length > width - 1 ? line[..(width - 1)] : line;
        return cut.TrimEnd(' ', ',', '.', ':', ';') + Ellipsis;
    }
}
