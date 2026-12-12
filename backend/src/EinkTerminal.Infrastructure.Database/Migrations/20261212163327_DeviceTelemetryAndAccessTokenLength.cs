using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EinkTerminal.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261212163327_DeviceTelemetryAndAccessTokenLength : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Pairing_AccessToken",
            table: "Devices",
            type: "character varying(512)",
            maxLength: 512,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(128)",
            oldMaxLength: 128);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Pairing_AccessToken",
            table: "Devices",
            type: "character varying(128)",
            maxLength: 128,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(512)",
            oldMaxLength: 512);
    }
}
