using EinkTerminal.Application.Features.Identity;

namespace EinkTerminal.Application.UnitTests.Identity;

public sealed class UserNameTests
{
    [Test]
    [DisplayName("given a name with spaces around it when normalizing then it is trimmed")]
    public async Task GivenANameWithSpacesAroundItWhenNormalizingThenItIsTrimmed()
    {
        var result = UserName.Normalize("  Sample Owner  ");

        await Assert.That(result.Value).IsEqualTo("Sample Owner");
    }

    [Test]
    [DisplayName("given no name when normalizing then it is required")]
    [Arguments(null, "auth.name.required")]
    [Arguments("   ", "auth.name.required")]
    public async Task GivenNoNameWhenNormalizingThenItIsRequired(string? name, string code)
    {
        var result = UserName.Normalize(name);

        await Assert.That(result.Error.Code).IsEqualTo(code);
    }

    [Test]
    [DisplayName("given a name longer than the maximum when normalizing then it is too long")]
    public async Task GivenANameLongerThanTheMaximumWhenNormalizingThenItIsTooLong()
    {
        var result = UserName.Normalize(new string('a', 101));

        await Assert.That(result.Error.Code).IsEqualTo("auth.name.too_long");
    }
}
