using EinkTerminal.Infrastructure.Apps.Options;

namespace EinkTerminal.Apps.UnitTests;

public sealed class ResolveRelativeAppsRootTests
{
    [Test]
    public async Task given_an_absolute_root_when_resolved_then_it_is_unchanged()
    {
        var absoluteRoot = Path.Combine(Path.GetTempPath(), "apps");

        var resolved = ResolveRelativeAppsRoot.ResolveAgainstBaseDirectory(absoluteRoot, Path.GetTempPath());

        await Assert.That(resolved).IsEqualTo(absoluteRoot);
    }

    [Test]
    public async Task given_a_relative_root_when_resolved_then_it_is_placed_under_the_base_directory()
    {
        var baseDirectory = Path.Combine(Path.GetTempPath(), "app-bin");

        var resolved = ResolveRelativeAppsRoot.ResolveAgainstBaseDirectory(Path.Combine("data", "apps"), baseDirectory);

        await Assert.That(resolved).IsEqualTo(Path.Combine(baseDirectory, "data", "apps"));
    }

    [Test]
    public async Task given_a_relative_root_when_post_configured_then_it_is_placed_under_the_application_base_directory()
    {
        var options = new AppsOptions { Root = Path.Combine("data", "apps") };

        new ResolveRelativeAppsRoot().PostConfigure(null, options);

        await Assert.That(options.Root).IsEqualTo(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "data", "apps")));
    }
}
