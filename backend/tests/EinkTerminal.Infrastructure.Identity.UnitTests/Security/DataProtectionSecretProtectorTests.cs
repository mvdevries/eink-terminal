using EinkTerminal.Infrastructure.Identity.Security;
using Microsoft.AspNetCore.DataProtection;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Security;

public sealed class DataProtectionSecretProtectorTests
{
    private readonly DataProtectionSecretProtector _protector =
        new(DataProtectionProvider.Create("EinkTerminalTests"));

    [Test]
    [DisplayName("given a secret when protecting then the ciphertext differs from the plaintext")]
    public async Task GivenASecretWhenProtectingThenTheCiphertextDiffersFromThePlaintext()
    {
        var cipher = _protector.Protect("super-secret-api-key");

        await Assert.That(cipher).IsNotEqualTo("super-secret-api-key");
    }

    [Test]
    [DisplayName("given a protected secret when unprotecting then the original is returned")]
    public async Task GivenAProtectedSecretWhenUnprotectingThenTheOriginalIsReturned()
    {
        var cipher = _protector.Protect("super-secret-api-key");

        var plaintext = _protector.Unprotect(cipher);

        await Assert.That(plaintext).IsEqualTo("super-secret-api-key");
    }
}
