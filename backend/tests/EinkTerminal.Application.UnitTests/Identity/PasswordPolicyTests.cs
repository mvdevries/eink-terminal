using EinkTerminal.Application.Features.Identity;

namespace EinkTerminal.Application.UnitTests.Identity;

public sealed class PasswordPolicyTests
{
    [Test]
    public async Task Given_a_password_of_eleven_characters_when_checked_then_it_is_rejected()
    {
        var acceptable = PasswordPolicy.IsAcceptable(new string('a', 11));

        await Assert.That(acceptable).IsFalse();
    }

    [Test]
    public async Task Given_a_password_of_twelve_characters_when_checked_then_it_is_accepted()
    {
        var acceptable = PasswordPolicy.IsAcceptable(new string('a', 12));

        await Assert.That(acceptable).IsTrue();
    }

    [Test]
    public async Task Given_no_password_when_checked_then_it_is_rejected()
    {
        var acceptable = PasswordPolicy.IsAcceptable(null);

        await Assert.That(acceptable).IsFalse();
    }
}
