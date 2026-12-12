using EinkTerminal.Domain.Identity;

namespace EinkTerminal.Infrastructure.Identity.UnitTests.Domain;

public sealed class IdentityAggregateTests
{
    [Test]
    public async Task given_a_username_and_hash_when_creating_a_user_then_the_user_carries_them_with_a_new_id()
    {
        var user = User.Create("owner", "hash-value");

        await Assert.That(user.Username).IsEqualTo("owner");
        await Assert.That(user.PasswordHash).IsEqualTo("hash-value");
        await Assert.That(user.Id.Value).IsNotEqualTo(Guid.Empty);
    }

    [Test]
    public async Task given_a_user_when_changing_the_password_then_the_hash_is_updated()
    {
        var user = User.Create("owner", "old-hash");

        user.ChangePassword("new-hash");

        await Assert.That(user.PasswordHash).IsEqualTo("new-hash");
    }

    [Test]
    public async Task given_a_name_and_secret_when_creating_a_token_then_it_starts_unused()
    {
        var token = ApiToken.Create("Claude", "ak_1", "protected");

        await Assert.That(token.Name).IsEqualTo("Claude");
        await Assert.That(token.KeyId).IsEqualTo("ak_1");
        await Assert.That(token.ProtectedSecret).IsEqualTo("protected");
        await Assert.That(token.LastUsedAt).IsNull();
    }

    [Test]
    public async Task given_a_token_when_marking_it_used_then_the_timestamp_is_recorded()
    {
        var token = ApiToken.Create("Claude", "ak_1", "protected");
        var usedAt = new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

        token.MarkUsed(usedAt);

        await Assert.That(token.LastUsedAt).IsEqualTo(usedAt);
    }
}
