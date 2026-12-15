using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class EfScreenNumbers(DatabaseContext context) : IScreenNumbers
{
    private const string UniqueViolation = "23505";

    public async Task<ScreenNumbers> ReserveVersionAsync(string screenIdentity, CancellationToken cancellationToken)
    {
        await RegisterScreenAsync(screenIdentity, cancellationToken);
        var rows = await context.Database
            .SqlQuery<ReservedNumbers>(
                $"""
                UPDATE "RenderScreens"
                SET "Versions" = "Versions" + 1
                WHERE "Identity" = {screenIdentity}
                RETURNING "Number", "Versions"
                """)
            .ToListAsync(cancellationToken);
        var reserved = rows.Single();
        return new ScreenNumbers(reserved.Number, reserved.Versions);
    }

    private async Task RegisterScreenAsync(string screenIdentity, CancellationToken cancellationToken)
    {
        try
        {
            await context.Database.ExecuteSqlAsync(
                $"""
                INSERT INTO "RenderScreens" ("Identity", "Versions")
                SELECT {screenIdentity}, 0
                WHERE NOT EXISTS (SELECT 1 FROM "RenderScreens" WHERE "Identity" = {screenIdentity})
                """,
                cancellationToken);
        }
        catch (PostgresException exception) when (exception.SqlState == UniqueViolation)
        {
        }
    }

    private sealed class ReservedNumbers
    {
        public long Number { get; init; }

        public long Versions { get; init; }
    }
}
