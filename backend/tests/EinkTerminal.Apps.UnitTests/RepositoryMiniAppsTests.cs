using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Infrastructure.Apps.Manifest;

namespace EinkTerminal.Apps.UnitTests;

public sealed class RepositoryMiniAppsTests
{
    public static IEnumerable<string> MiniAppFolders() =>
        Directory.GetDirectories(MiniAppsRoot()).Select(Path.GetFileName).OfType<string>().Order();

    [Test]
    [DisplayName("given a mini-app in the repository when its manifest is validated then it is valid and its slug is the folder name")]
    [MethodDataSource(nameof(MiniAppFolders))]
    public async Task GivenAMiniAppInTheRepositoryWhenItsManifestIsValidatedThenItIsValidAndItsSlugIsTheFolderName(string folder)
    {
        var json = await File.ReadAllTextAsync(Path.Combine(MiniAppsRoot(), folder, "app.json"));

        var manifest = AppManifestReader.Read(json);
        var result = new AppManifestValidator(TestData.Options()).Validate(manifest.Value);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Slug).IsEqualTo(folder);
    }

    [Test]
    [DisplayName("given a mini-app in the repository when reading its manifest then it has a dutch translation of its name")]
    [MethodDataSource(nameof(MiniAppFolders))]
    public async Task GivenAMiniAppInTheRepositoryWhenReadingItsManifestThenItHasADutchTranslationOfItsName(string folder)
    {
        var json = await File.ReadAllTextAsync(Path.Combine(MiniAppsRoot(), folder, "app.json"));

        var manifest = AppManifestReader.Read(json).Value;

        await Assert.That(manifest.Translations).IsNotNull();
        await Assert.That(manifest.Translations!["nl"].Name).IsNotNull();
    }

    private static string MiniAppsRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "mini-apps")))
        {
            directory = directory.Parent;
        }

        return Path.Combine(directory?.FullName ?? throw new DirectoryNotFoundException("mini-apps"), "mini-apps");
    }
}
