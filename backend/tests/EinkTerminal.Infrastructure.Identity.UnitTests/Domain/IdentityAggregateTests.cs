using EinkTerminal.Domain.Identity;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Domain;

public sealed class IdentityAggregateTests
{
    [Test]
    [DisplayName("given a username and hash when creating a user then the user carries them with a new id")]
    public async Task GivenAUsernameAndHashWhenCreatingAUserThenTheUserCarriesThemWithANewId()
    {
        var user = User.Create("owner", "Owner", "hash-value");

        await Assert.That(user.Username).IsEqualTo("owner");
        await Assert.That(user.PasswordHash).IsEqualTo("hash-value");
        await Assert.That(user.Id.Value).IsNotEqualTo(Guid.Empty);
    }

    [Test]
    [DisplayName("given a user when changing the password then the hash is updated")]
    public async Task GivenAUserWhenChangingThePasswordThenTheHashIsUpdated()
    {
        var user = User.Create("owner", "Owner", "old-hash");

        user.ChangePassword("new-hash");

        await Assert.That(user.PasswordHash).IsEqualTo("new-hash");
    }

    [Test]
    [DisplayName("given a name and secret when creating a token then it starts unused")]
    public async Task GivenANameAndSecretWhenCreatingATokenThenItStartsUnused()
    {
        var token = ApiToken.Create("Claude", "ak_1", "protected");

        await Assert.That(token.Name).IsEqualTo("Claude");
        await Assert.That(token.KeyId).IsEqualTo("ak_1");
        await Assert.That(token.ProtectedSecret).IsEqualTo("protected");
        await Assert.That(token.LastUsedAt).IsNull();
    }

    [Test]
    [DisplayName("given a token when marking it used then the timestamp is recorded")]
    public async Task GivenATokenWhenMarkingItUsedThenTheTimestampIsRecorded()
    {
        var token = ApiToken.Create("Claude", "ak_1", "protected");
        var usedAt = new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

        token.MarkUsed(usedAt);

        await Assert.That(token.LastUsedAt).IsEqualTo(usedAt);
    }
}
