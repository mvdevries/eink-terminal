using EinkTerminal.Infrastructure.Identity.Security;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Security;

public sealed class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Test]
    public async Task given_a_hashed_password_when_verifying_the_same_password_then_it_succeeds()
    {
        var hash = _hasher.Hash("correct-horse-battery");

        var verified = _hasher.Verify("correct-horse-battery", hash);

        await Assert.That(verified).IsTrue();
    }

    [Test]
    public async Task given_a_hashed_password_when_verifying_a_different_password_then_it_fails()
    {
        var hash = _hasher.Hash("correct-horse-battery");

        var verified = _hasher.Verify("wrong-password", hash);

        await Assert.That(verified).IsFalse();
    }

    [Test]
    public async Task given_the_same_password_when_hashing_twice_then_the_hashes_differ()
    {
        var first = _hasher.Hash("correct-horse-battery");
        var second = _hasher.Hash("correct-horse-battery");

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    public async Task given_a_malformed_hash_when_verifying_then_it_fails()
    {
        var verified = _hasher.Verify("correct-horse-battery", "not-a-valid-hash");

        await Assert.That(verified).IsFalse();
    }
}
