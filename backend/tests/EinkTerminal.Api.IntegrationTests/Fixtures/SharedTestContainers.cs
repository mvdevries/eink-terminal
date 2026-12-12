using Testcontainers.PostgreSql;

namespace EinkTerminal.Api.IntegrationTests.Fixtures;

public static class SharedTestContainers
{
    public static readonly Lazy<Task<PostgreSqlContainer>> Postgres = new(async () =>
    {
        var container = new PostgreSqlBuilder("postgres:18")
            .WithCommand("-c", "max_connections=500")
            .Build();

        await container.StartAsync();
        return container;
    });
}
