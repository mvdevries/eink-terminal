using System.Globalization;
using System.Text;

namespace EinkTerminal.Application.Features.Rendering;

public static class RenderFilename
{
    public const int MaxLength = 30;
    public const int ScreenKeyLength = 13;
    public const int TimestampLength = 10;

    public const int VersionLength = MaxLength - ScreenKeyLength - TimestampLength - 2;
    private const int MaxSlugRoom = 8;
    private const string FallbackSlug = "view";

    public static string Build(string slug, long screenNumber, long version, long firstSeenUnixSeconds)
    {
        var screenKey = ScreenKey(slug, screenNumber);
        var versionCode = ScrambledCode.Encode(version, VersionLength);
        var timestamp = firstSeenUnixSeconds.ToString("D" + TimestampLength, CultureInfo.InvariantCulture);
        return $"{screenKey}-{versionCode}-{timestamp}";
    }

    public static string ScreenIdentityOf(RenderTarget target) =>
        target.SlideViewId is { } slideViewId
            ? slideViewId.Value.ToString("N", CultureInfo.InvariantCulture)
            : target.ViewId is { } viewId
                ? viewId.Value.ToString("N", CultureInfo.InvariantCulture)
                : target.Slug;

    public static string ScreenKey(string slug, long screenNumber)
    {
        var slugPart = ShortSlug(slug);
        var screenCode = ScrambledCode.Encode(screenNumber, ScreenKeyLength - slugPart.Length - 1);
        return $"{slugPart}-{screenCode}";
    }

    private static string ShortSlug(string slug)
    {
        var safeSlug = Slugify(slug);
        return safeSlug.Length > MaxSlugRoom ? safeSlug[..MaxSlugRoom].TrimEnd('-') : safeSlug;
    }

    private static string Slugify(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var character in value)
        {
            if (char.IsAsciiLetterOrDigit(character))
            {
                builder.Append(char.ToLowerInvariant(character));
            }
            else if (builder.Length > 0 && builder[^1] != '-')
            {
                builder.Append('-');
            }
        }

        var slug = builder.ToString().Trim('-');
        return slug.Length == 0 ? FallbackSlug : slug;
    }
}
