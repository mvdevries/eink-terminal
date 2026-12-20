using System.Globalization;
using System.Text.RegularExpressions;

namespace EinkTerminal.Api.Endpoints.Internal;

public sealed partial record SleepingView(TimeOnly? From, TimeOnly? Until, TimeOnly? Now, bool Night, string? Next, SystemViewTexts Texts)
{
    private const int MaxNextLength = 30;

    public static SleepingView Parse(string? from, string? until, string? now, string? night, string? next, SystemViewTexts texts) =>
        new(
            ParseTime(from),
            ParseTime(until),
            ParseTime(now),
            string.Equals(night?.Trim(), "true", StringComparison.OrdinalIgnoreCase),
            NormalizeNext(next),
            texts);

    public static TimeOnly? ParseTime(string? value)
    {
        if (value is null || !StrictTime().IsMatch(value))
        {
            return null;
        }

        return TimeOnly.ParseExact(value, "HH:mm", CultureInfo.InvariantCulture);
    }

    public static double Progress(TimeOnly? from, TimeOnly? until, TimeOnly? now)
    {
        if (from is null || until is null || now is null)
        {
            return 0;
        }

        var total = MinutesBetween(from.Value, until.Value);
        if (total == 0)
        {
            return 0;
        }

        var elapsed = MinutesBetween(from.Value, now.Value);
        return Math.Clamp((double)elapsed / total, 0, 1);
    }

    public double Progress() => Progress(From, Until, Now);

    public string MainText => Until is null ? Texts.Sleeping : SystemViewTexts.Format(Texts.SleepingUntil, Format(Until));

    public string SubText
    {
        get
        {
            var updated = Now is null ? string.Empty : SystemViewTexts.Format(Texts.LastUpdated, Format(Now));
            if (!Night && Next is null)
            {
                return updated;
            }

            var following = Next is null ? string.Empty : SystemViewTexts.Format(Texts.Next, Next);
            return string.Join(" · ", new[] { following, updated }.Where(part => part.Length > 0));
        }
    }

    public static string Format(TimeOnly? time) =>
        time?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? string.Empty;

    private static int MinutesBetween(TimeOnly from, TimeOnly to)
    {
        var difference = (to.Hour * 60 + to.Minute) - (from.Hour * 60 + from.Minute);
        return (difference + 24 * 60) % (24 * 60);
    }

    private static string? NormalizeNext(string? next)
    {
        var value = SystemViewText.Shorten(next, MaxNextLength);
        return value.Length == 0 ? null : value;
    }

    [GeneratedRegex("^([01][0-9]|2[0-3]):[0-5][0-9]\\z", RegexOptions.CultureInvariant)]
    private static partial Regex StrictTime();
}
