using EinkTerminal.Application.Features.Identity;

namespace EinkTerminal.Application.UnitTests.Identity;

public sealed class PasswordPolicyTests
{
    [Test]
    [DisplayName("given a password of seven characters when checked then it is rejected")]
    public async Task GivenAPasswordOfSevenCharactersWhenCheckedThenItIsRejected()
    {
        var acceptable = PasswordPolicy.IsAcceptable(new string('a', 7));

        await Assert.That(acceptable).IsFalse();
    }

    [Test]
    [DisplayName("given a password of eight characters when checked then it is accepted")]
    public async Task GivenAPasswordOfEightCharactersWhenCheckedThenItIsAccepted()
    {
        var acceptable = PasswordPolicy.IsAcceptable(new string('a', 8));

        await Assert.That(acceptable).IsTrue();
    }

    [Test]
    [DisplayName("given no password when checked then it is rejected")]
    public async Task GivenNoPasswordWhenCheckedThenItIsRejected()
    {
        var acceptable = PasswordPolicy.IsAcceptable(null);

        await Assert.That(acceptable).IsFalse();
    }
}
