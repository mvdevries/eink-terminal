using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Infrastructure.Rendering;

namespace EinkTerminal.Api.IntegrationTests.Rendering;

public sealed class EfRenderRepositoryExpiryTests
{
    [Test]
    [DisplayName("given a stored render when extending its expiry then the new expiry is persisted without a new row")]
    public async Task GivenAStoredRenderWhenExtendingItsExpiryThenTheNewExpiryIsPersistedWithoutANewRow()
    {
        var postgres = await SharedTestContainers.Postgres.Value;
        var database = await TestDatabase.CreateAsync(postgres.GetConnectionString());
        try
        {
            var expires = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var render = Render.Succeeded(null, null, 800, 480, "a.png", "h1", "a", 1, expires);
            await database.PersistAsync(render);

            await using (var context = database.CreateContext())
            {
                await new EfRenderRepository(context).ExtendExpiryAsync(render.Id, expires.AddHours(2), CancellationToken.None);
            }

            await using var verifyContext = database.CreateContext();
            var repository = new EfRenderRepository(verifyContext);
            var stored = await repository.GetAsync(render.Id, CancellationToken.None);
            var all = await repository.ListPageAsync(null, null, null, 50, CancellationToken.None);
            await Assert.That(stored!.ExpiresAt).IsEqualTo(expires.AddHours(2));
            await Assert.That(all.Count).IsEqualTo(1);
        }
        finally
        {
            await database.DropAsync();
        }
    }
}
