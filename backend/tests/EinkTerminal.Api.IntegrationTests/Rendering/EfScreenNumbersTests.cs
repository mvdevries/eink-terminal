using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Infrastructure.Rendering;

namespace EinkTerminal.Api.IntegrationTests.Rendering;

[ClassDataSource<SharedDatabase>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(EfScreenNumbersTests))]
public sealed class EfScreenNumbersTests(SharedDatabase shared)
{
    private TestDatabase Database => shared.Database;

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public async Task ResetAsync() => await Database.ResetAsync();

    [Test]
    [DisplayName("given a new screen when reserving twice then it keeps its number and counts up its versions")]
    public async Task GivenANewScreenWhenReservingTwiceThenItKeepsItsNumberAndCountsUpItsVersions()
    {
        await using var context = Database.CreateContext();
        var numbers = new EfScreenNumbers(context);

        var first = await numbers.ReserveVersionAsync("screen-a", CancellationToken.None);
        var second = await numbers.ReserveVersionAsync("screen-a", CancellationToken.None);

        await Assert.That(second.Screen).IsEqualTo(first.Screen);
        await Assert.That(first.Version).IsEqualTo(1);
        await Assert.That(second.Version).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given two screens when reserving then each gets its own number")]
    public async Task GivenTwoScreensWhenReservingThenEachGetsItsOwnNumber()
    {
        await using var context = Database.CreateContext();
        var numbers = new EfScreenNumbers(context);

        var first = await numbers.ReserveVersionAsync("screen-a", CancellationToken.None);
        var second = await numbers.ReserveVersionAsync("screen-b", CancellationToken.None);

        await Assert.That(second.Screen).IsNotEqualTo(first.Screen);
    }

    [Test]
    [DisplayName("given many reservations of one screen when a new screen is added then screen numbers are not used up by versions")]
    public async Task GivenManyReservationsOfOneScreenWhenANewScreenIsAddedThenScreenNumbersAreNotUsedUpByVersions()
    {
        await using var context = Database.CreateContext();
        var numbers = new EfScreenNumbers(context);
        var first = await numbers.ReserveVersionAsync("screen-a", CancellationToken.None);
        for (var round = 0; round < 10; round++)
        {
            await numbers.ReserveVersionAsync("screen-a", CancellationToken.None);
        }

        var second = await numbers.ReserveVersionAsync("screen-b", CancellationToken.None);

        await Assert.That(second.Screen).IsEqualTo(first.Screen + 1);
    }
}
