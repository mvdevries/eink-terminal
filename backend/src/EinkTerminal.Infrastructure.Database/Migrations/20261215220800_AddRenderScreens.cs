using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EinkTerminal.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261215220800_AddRenderScreens : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            CREATE TABLE "RenderScreens" (
                "Number" bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                "Identity" character varying(128) NOT NULL UNIQUE,
                "Versions" bigint NOT NULL
            );
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TABLE "RenderScreens";""");
    }
}
