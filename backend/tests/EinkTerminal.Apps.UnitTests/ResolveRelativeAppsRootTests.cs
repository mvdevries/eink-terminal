using EinkTerminal.Infrastructure.Apps.Options;

namespace EinkTerminal.Apps.UnitTests;

public sealed class ResolveRelativeAppsRootTests
{
    [Test]
    [DisplayName("given an absolute root when resolved then it is unchanged")]
    public async Task GivenAnAbsoluteRootWhenResolvedThenItIsUnchanged()
    {
        var absoluteRoot = Path.Combine(Path.GetTempPath(), "apps");

        var resolved = ResolveRelativeAppsRoot.ResolveAgainstBaseDirectory(absoluteRoot, Path.GetTempPath());

        await Assert.That(resolved).IsEqualTo(absoluteRoot);
    }

    [Test]
    [DisplayName("given a relative root when resolved then it is placed under the base directory")]
    public async Task GivenARelativeRootWhenResolvedThenItIsPlacedUnderTheBaseDirectory()
    {
        var baseDirectory = Path.Combine(Path.GetTempPath(), "app-bin");

        var resolved = ResolveRelativeAppsRoot.ResolveAgainstBaseDirectory(Path.Combine("data", "apps"), baseDirectory);

        await Assert.That(resolved).IsEqualTo(Path.Combine(baseDirectory, "data", "apps"));
    }

    [Test]
    [DisplayName("given a relative root when post configured then it is placed under the application base directory")]
    public async Task GivenARelativeRootWhenPostConfiguredThenItIsPlacedUnderTheApplicationBaseDirectory()
    {
        var options = new AppsOptions { Root = Path.Combine("data", "apps") };

        new ResolveRelativeAppsRoot().PostConfigure(null, options);

        await Assert.That(options.Root).IsEqualTo(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "data", "apps")));
    }
}
