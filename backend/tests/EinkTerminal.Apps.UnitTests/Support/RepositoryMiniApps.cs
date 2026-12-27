namespace EinkTerminal.Apps.UnitTests.Support;

public static class RepositoryMiniApps
{
    public static string Root()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "mini-apps")))
        {
            directory = directory.Parent;
        }

        return Path.Combine(directory?.FullName ?? throw new DirectoryNotFoundException("mini-apps"), "mini-apps");
    }

    public static Task<string> ReadDataScriptAsync(string slug) =>
        File.ReadAllTextAsync(Path.Combine(Root(), slug, "data.js"));
}
