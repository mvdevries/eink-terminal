using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Apps.Options;

public sealed class ResolveRelativeAppsRoot : IPostConfigureOptions<AppsOptions>
{
    public void PostConfigure(string? name, AppsOptions options) =>
        options.Root = ResolveAgainstBaseDirectory(options.Root, AppContext.BaseDirectory);

    public static string ResolveAgainstBaseDirectory(string root, string baseDirectory) =>
        Path.IsPathRooted(root) ? root : Path.GetFullPath(Path.Combine(baseDirectory, root));
}
