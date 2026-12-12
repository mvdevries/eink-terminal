using EinkTerminal.Infrastructure.Identity.Security;
using Microsoft.AspNetCore.DataProtection;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Security;

public sealed class DataProtectionSecretProtectorTests
{
    private readonly DataProtectionSecretProtector _protector =
        new(DataProtectionProvider.Create("EinkTerminalTests"));

    [Test]
    public async Task given_a_secret_when_protecting_then_the_ciphertext_differs_from_the_plaintext()
    {
        var cipher = _protector.Protect("super-secret-api-key");

        await Assert.That(cipher).IsNotEqualTo("super-secret-api-key");
    }

    [Test]
    public async Task given_a_protected_secret_when_unprotecting_then_the_original_is_returned()
    {
        var cipher = _protector.Protect("super-secret-api-key");

        var plaintext = _protector.Unprotect(cipher);

        await Assert.That(plaintext).IsEqualTo("super-secret-api-key");
    }
}
