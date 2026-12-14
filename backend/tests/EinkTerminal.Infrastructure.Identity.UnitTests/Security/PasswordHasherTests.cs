using EinkTerminal.Infrastructure.Identity.Security;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Security;

public sealed class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Test]
    [DisplayName("given a hashed password when verifying the same password then it succeeds")]
    public async Task GivenAHashedPasswordWhenVerifyingTheSamePasswordThenItSucceeds()
    {
        var hash = _hasher.Hash("correct-horse-battery");

        var verified = _hasher.Verify("correct-horse-battery", hash);

        await Assert.That(verified).IsTrue();
    }

    [Test]
    [DisplayName("given a hashed password when verifying a different password then it fails")]
    public async Task GivenAHashedPasswordWhenVerifyingADifferentPasswordThenItFails()
    {
        var hash = _hasher.Hash("correct-horse-battery");

        var verified = _hasher.Verify("wrong-password", hash);

        await Assert.That(verified).IsFalse();
    }

    [Test]
    [DisplayName("given the same password when hashing twice then the hashes differ")]
    public async Task GivenTheSamePasswordWhenHashingTwiceThenTheHashesDiffer()
    {
        var first = _hasher.Hash("correct-horse-battery");
        var second = _hasher.Hash("correct-horse-battery");

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    [DisplayName("given a malformed hash when verifying then it fails")]
    public async Task GivenAMalformedHashWhenVerifyingThenItFails()
    {
        var verified = _hasher.Verify("correct-horse-battery", "not-a-valid-hash");

        await Assert.That(verified).IsFalse();
    }
}
