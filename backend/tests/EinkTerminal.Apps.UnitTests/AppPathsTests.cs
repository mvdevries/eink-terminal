using EinkTerminal.Infrastructure.Apps.Packaging;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppPathsTests
{
    [Test]
    [DisplayName("given a normal relative path when checked then it is safe")]
    [Arguments("views/full.html")]
    [Arguments("assets/style.css")]
    [Arguments("data.js")]
    public async Task GivenANormalRelativePathWhenCheckedThenItIsSafe(string path)
    {
        var safe = AppPaths.IsSafeRelativePath(path);

        await Assert.That(safe).IsTrue();
    }

    [Test]
    [DisplayName("given an escaping path when checked then it is unsafe")]
    [Arguments("../secret.js")]
    [Arguments("views/../../etc/passwd")]
    [Arguments("/etc/passwd")]
    [Arguments("C:/windows/system32")]
    [Arguments("..")]
    [Arguments("")]
    public async Task GivenAnEscapingPathWhenCheckedThenItIsUnsafe(string path)
    {
        var safe = AppPaths.IsSafeRelativePath(path);

        await Assert.That(safe).IsFalse();
    }

    [Test]
    [DisplayName("given a backslash path when checked then it is unsafe")]
    public async Task GivenABackslashPathWhenCheckedThenItIsUnsafe()
    {
        var safe = AppPaths.IsSafeRelativePath("views\\..\\secret.js");

        await Assert.That(safe).IsFalse();
    }

    [Test]
    [DisplayName("given an allowed extension when checked then it is allowed")]
    public async Task GivenAnAllowedExtensionWhenCheckedThenItIsAllowed()
    {
        var allowed = AppPaths.HasAllowedExtension("app.js", [".js", ".css"]);

        await Assert.That(allowed).IsTrue();
    }

    [Test]
    [DisplayName("given a disallowed extension when checked then it is rejected")]
    public async Task GivenADisallowedExtensionWhenCheckedThenItIsRejected()
    {
        var allowed = AppPaths.HasAllowedExtension("malware.exe", [".js", ".css"]);

        await Assert.That(allowed).IsFalse();
    }
}
