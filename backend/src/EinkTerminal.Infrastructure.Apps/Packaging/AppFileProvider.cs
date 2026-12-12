using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Infrastructure.Apps.Options;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Apps.Packaging;

public sealed class AppFileProvider(IOptions<AppsOptions> options) : IAppFileProvider
{
    private static readonly IReadOnlyDictionary<string, string> ContentTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        [".html"] = "text/html; charset=utf-8",
        [".htm"] = "text/html; charset=utf-8",
        [".css"] = "text/css; charset=utf-8",
        [".js"] = "text/javascript; charset=utf-8",
        [".mjs"] = "text/javascript; charset=utf-8",
        [".json"] = "application/json; charset=utf-8",
        [".svg"] = "image/svg+xml",
        [".png"] = "image/png",
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".gif"] = "image/gif",
        [".webp"] = "image/webp",
        [".woff"] = "font/woff",
        [".woff2"] = "font/woff2",
        [".ttf"] = "font/ttf",
        [".otf"] = "font/otf",
        [".txt"] = "text/plain; charset=utf-8",
        [".map"] = "application/json; charset=utf-8",
    };

    private readonly AppsOptions _options = options.Value;

    public AppFileResult? Resolve(string slug, string relativePath)
    {
        if (!IsSafeSlug(slug) || !AppPaths.IsSafeRelativePath(relativePath))
        {
            return null;
        }

        var appDirectory = Path.GetFullPath(Path.Combine(_options.Root, slug));
        var root = appDirectory.EndsWith(Path.DirectorySeparatorChar)
            ? appDirectory
            : appDirectory + Path.DirectorySeparatorChar;

        var fullPath = Path.GetFullPath(Path.Combine(appDirectory, AppPaths.Normalize(relativePath)));

        if (!fullPath.StartsWith(root, StringComparison.Ordinal) || !File.Exists(fullPath))
        {
            return null;
        }

        return new AppFileResult(fullPath, ContentTypeFor(fullPath));
    }

    private static bool IsSafeSlug(string slug) =>
        !string.IsNullOrWhiteSpace(slug) && !slug.Contains('/') && !slug.Contains('\\') && slug is not ("." or "..");

    private static string ContentTypeFor(string path)
    {
        var extension = Path.GetExtension(path);

        return ContentTypes.TryGetValue(extension, out var contentType)
            ? contentType
            : "application/octet-stream";
    }
}
