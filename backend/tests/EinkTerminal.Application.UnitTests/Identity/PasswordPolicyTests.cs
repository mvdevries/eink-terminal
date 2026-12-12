using EinkTerminal.Application.Features.Identity;

namespace EinkTerminal.Application.UnitTests.Identity;

public sealed class PasswordPolicyTests
{
    [Test]
    public async Task Given_a_password_of_seven_characters_when_checked_then_it_is_rejected()
    {
        var acceptable = PasswordPolicy.IsAcceptable(new string('a', 7));

        await Assert.That(acceptable).IsFalse();
    }

    [Test]
    public async Task Given_a_password_of_eight_characters_when_checked_then_it_is_accepted()
    {
        var acceptable = PasswordPolicy.IsAcceptable(new string('a', 8));

        await Assert.That(acceptable).IsTrue();
    }

    [Test]
    public async Task Given_no_password_when_checked_then_it_is_rejected()
    {
        var acceptable = PasswordPolicy.IsAcceptable(null);

        await Assert.That(acceptable).IsFalse();
    }
}
