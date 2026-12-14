using TUnit.Core.Interfaces;

namespace EinkTerminal.Api.IntegrationTests.Fixtures;

public sealed class SharedDatabase : IAsyncInitializer, IAsyncDisposable
{
    public TestDatabase Database { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var postgres = await SharedTestContainers.Postgres.Value;
        Database = await TestDatabase.CreateAsync(postgres.GetConnectionString());
    }

    public async ValueTask DisposeAsync()
    {
        if (Database is not null)
        {
            await Database.DropAsync();
        }
    }
}
