namespace EinkTerminal.Infrastructure.Apps.Packaging;

public static class AppPaths
{
    public const string ManifestFileName = "app.json";

    public static bool IsSafeRelativePath(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return false;
        }

        var normalized = relativePath.Replace('\\', '/');

        if (normalized.StartsWith('/') || normalized.Contains(':'))
        {
            return false;
        }

        var segments = normalized.Split('/', StringSplitOptions.None);

        foreach (var segment in segments)
        {
            if (segment is "" or "." or "..")
            {
                return false;
            }
        }

        return true;
    }

    public static string Normalize(string relativePath) => relativePath.Replace('\\', '/');

    public static bool HasAllowedExtension(string relativePath, IReadOnlyList<string> allowedExtensions)
    {
        var extension = System.IO.Path.GetExtension(relativePath);

        if (string.IsNullOrEmpty(extension))
        {
            return false;
        }

        foreach (var allowed in allowedExtensions)
        {
            if (string.Equals(extension, allowed, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
