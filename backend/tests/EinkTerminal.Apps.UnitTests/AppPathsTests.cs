using EinkTerminal.Infrastructure.Apps.Packaging;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppPathsTests
{
    [Test]
    [Arguments("views/full.html")]
    [Arguments("assets/style.css")]
    [Arguments("data.js")]
    public async Task given_a_normal_relative_path_when_checked_then_it_is_safe(string path)
    {
        var safe = AppPaths.IsSafeRelativePath(path);

        await Assert.That(safe).IsTrue();
    }

    [Test]
    [Arguments("../secret.js")]
    [Arguments("views/../../etc/passwd")]
    [Arguments("/etc/passwd")]
    [Arguments("C:/windows/system32")]
    [Arguments("..")]
    [Arguments("")]
    public async Task given_an_escaping_path_when_checked_then_it_is_unsafe(string path)
    {
        var safe = AppPaths.IsSafeRelativePath(path);

        await Assert.That(safe).IsFalse();
    }

    [Test]
    public async Task given_a_backslash_path_when_checked_then_it_is_unsafe()
    {
        var safe = AppPaths.IsSafeRelativePath("views\\..\\secret.js");

        await Assert.That(safe).IsFalse();
    }

    [Test]
    public async Task given_an_allowed_extension_when_checked_then_it_is_allowed()
    {
        var allowed = AppPaths.HasAllowedExtension("app.js", [".js", ".css"]);

        await Assert.That(allowed).IsTrue();
    }

    [Test]
    public async Task given_a_disallowed_extension_when_checked_then_it_is_rejected()
    {
        var allowed = AppPaths.HasAllowedExtension("malware.exe", [".js", ".css"]);

        await Assert.That(allowed).IsFalse();
    }
}
