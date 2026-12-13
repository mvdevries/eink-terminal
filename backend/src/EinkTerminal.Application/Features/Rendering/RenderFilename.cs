using System.Globalization;
using System.Text;

namespace EinkTerminal.Application.Features.Rendering;

public static class RenderFilename
{
    public const int MaxLength = 30;

    private const int HashLength = 8;
    private const int TimestampLength = 10;
    private const int SlugRoom = MaxLength - HashLength - TimestampLength - 2;

    public static string Build(string slug, string contentHash, long firstSeenUnixSeconds)
    {
        var hash = contentHash.Length >= HashLength
            ? contentHash[..HashLength]
            : contentHash.PadRight(HashLength, '0');
        var timestamp = firstSeenUnixSeconds.ToString("D" + TimestampLength, CultureInfo.InvariantCulture);
        var safeSlug = Slugify(slug);
        return $"{safeSlug}-{hash}-{timestamp}";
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
        if (slug.Length == 0)
        {
            slug = "view";
        }

        return slug.Length > SlugRoom ? slug[..SlugRoom].TrimEnd('-') : slug;
    }
}
