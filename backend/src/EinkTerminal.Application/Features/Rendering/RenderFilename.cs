using System.Globalization;
using System.Text;

namespace EinkTerminal.Application.Features.Rendering;

public static class RenderFilename
{
    public const int MaxLength = 30;
    public const int ScreenKeyLength = 13;
    public const int TimestampLength = 10;

    private const int ContentHashLength = MaxLength - ScreenKeyLength - TimestampLength - 2;
    private const int MaxSlugRoom = 8;
    private const string FallbackSlug = "view";

    public static string Build(string slug, string screenIdentity, string contentHash, long firstSeenUnixSeconds)
    {
        var screenKey = ScreenKey(slug, screenIdentity);
        var hash = PadOrCut(contentHash, ContentHashLength);
        var timestamp = firstSeenUnixSeconds.ToString("D" + TimestampLength, CultureInfo.InvariantCulture);
        return $"{screenKey}-{hash}-{timestamp}";
    }

    public static string ScreenIdentityOf(RenderTarget target) =>
        target.SlideViewId is { } slideViewId
            ? slideViewId.Value.ToString("N", CultureInfo.InvariantCulture)
            : target.ViewId is { } viewId
                ? viewId.Value.ToString("N", CultureInfo.InvariantCulture)
                : target.Slug;

    public static string ScreenKey(string slug, string screenIdentity)
    {
        var slugPart = ShortSlug(slug);
        var identityHashLength = ScreenKeyLength - slugPart.Length - 1;
        var identityHash = ContentHash.Compute(screenIdentity)[..identityHashLength];
        return $"{slugPart}-{identityHash}";
    }

    private static string ShortSlug(string slug)
    {
        var safeSlug = Slugify(slug);
        return safeSlug.Length > MaxSlugRoom ? safeSlug[..MaxSlugRoom].TrimEnd('-') : safeSlug;
    }

    private static string PadOrCut(string value, int length) =>
        value.Length >= length ? value[..length] : value.PadRight(length, '0');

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
