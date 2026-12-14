using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.Identity;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Infrastructure.Identity.Security;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Api.IntegrationTests.Identity;

[ClassDataSource<SharedDatabase>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(UserNameTests))]
public sealed class UserNameTests(SharedDatabase shared)
{
    private TestDatabase Database => shared.Database;

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public Task ResetAsync() => Database.ResetAsync();

    [Test]
    [DisplayName("given a setup when creating the owner then the name is the given name or the username")]
    [Arguments("  Sample Owner  ", "Sample Owner")]
    [Arguments(null, "owner")]
    public async Task GivenASetupWhenCreatingTheOwnerThenTheNameIsTheGivenNameOrTheUsername(string? name, string expected)
    {
        await using var context = Database.CreateContext();

        var result = await new CreateOwnerHandler(context, new PasswordHasher()).ExecuteAsync("owner", name, "a-long-password", CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Name).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given an owner when renaming then the new name is stored")]
    public async Task GivenAnOwnerWhenRenamingThenTheNewNameIsStored()
    {
        var owner = User.Create("owner", "owner", "hash");
        await Database.PersistAsync(owner);
        await using var context = Database.CreateContext();

        var result = await new RenameUserHandler(context).ExecuteAsync(owner.Id, " New Name ", CancellationToken.None);
        var stored = await Database.QueryAsync(query => query.Users.AsNoTracking().SingleAsync());

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(stored.Name).IsEqualTo("New Name");
    }

    [Test]
    [DisplayName("given an empty name when renaming then it is refused and the old name stays")]
    public async Task GivenAnEmptyNameWhenRenamingThenItIsRefusedAndTheOldNameStays()
    {
        var owner = User.Create("owner", "Old Name", "hash");
        await Database.PersistAsync(owner);
        await using var context = Database.CreateContext();

        var result = await new RenameUserHandler(context).ExecuteAsync(owner.Id, "   ", CancellationToken.None);
        var stored = await Database.QueryAsync(query => query.Users.AsNoTracking().SingleAsync());

        await Assert.That(result.Error.Code).IsEqualTo("auth.name.required");
        await Assert.That(stored.Name).IsEqualTo("Old Name");
    }
}
