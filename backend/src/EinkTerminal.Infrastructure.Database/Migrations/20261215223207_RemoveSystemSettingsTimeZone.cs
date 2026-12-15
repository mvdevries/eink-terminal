using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EinkTerminal.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261215223207_RemoveSystemSettingsTimeZone : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "TimeZone",
            table: "SystemSettings");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "TimeZone",
            table: "SystemSettings",
            type: "character varying(64)",
            maxLength: 64,
            nullable: false,
            defaultValue: "");
    }
}
