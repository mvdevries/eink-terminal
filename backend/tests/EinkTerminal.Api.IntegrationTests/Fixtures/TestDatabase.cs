using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EinkTerminal.Api.IntegrationTests.Fixtures;

public sealed class TestDatabase
{
    private readonly string _adminConnectionString;
    private readonly string _databaseName;

    private TestDatabase(string adminConnectionString, string databaseName, string connectionString)
    {
        _adminConnectionString = adminConnectionString;
        _databaseName = databaseName;
        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    public static async Task<TestDatabase> CreateAsync(string adminConnectionString)
    {
        var databaseName = $"eink_{Guid.NewGuid():N}";

        await using (var admin = new NpgsqlConnection(adminConnectionString))
        {
            await admin.OpenAsync();
            await using var command = admin.CreateCommand();
            command.CommandText = $"CREATE DATABASE \"{databaseName}\"";
            await command.ExecuteNonQueryAsync();
        }

        var connectionString = new NpgsqlConnectionStringBuilder(adminConnectionString) { Database = databaseName }.ConnectionString;
        var database = new TestDatabase(adminConnectionString, databaseName, connectionString);
        await using var context = database.CreateContext();
        await context.Database.MigrateAsync();
        return database;
    }

    public DatabaseContext CreateContext() =>
        new(new DbContextOptionsBuilder<DatabaseContext>().UseNpgsql(ConnectionString).Options);

    public async Task PersistAsync(params object[] entities)
    {
        await using var context = CreateContext();
        context.AddRange(entities);
        await context.SaveChangesAsync();
    }

    public async Task<T> QueryAsync<T>(Func<DatabaseContext, Task<T>> query)
    {
        await using var context = CreateContext();
        return await query(context);
    }

    public async Task ResetAsync()
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            DO $$
            DECLARE statement text;
            BEGIN
                SELECT 'TRUNCATE TABLE ' || string_agg(format('%I.%I', schemaname, tablename), ', ') || ' RESTART IDENTITY CASCADE'
                INTO statement
                FROM pg_tables
                WHERE schemaname = 'public' AND tablename <> '__EFMigrationsHistory';
                IF statement IS NOT NULL THEN
                    EXECUTE statement;
                END IF;
            END $$;
            """;
        await command.ExecuteNonQueryAsync();
    }

    public async Task DropAsync()
    {
        NpgsqlConnection.ClearAllPools();

        await using var admin = new NpgsqlConnection(_adminConnectionString);
        await admin.OpenAsync();
        await using var command = admin.CreateCommand();
        command.CommandText = $"DROP DATABASE IF EXISTS \"{_databaseName}\" WITH (FORCE)";
        await command.ExecuteNonQueryAsync();
    }
}
