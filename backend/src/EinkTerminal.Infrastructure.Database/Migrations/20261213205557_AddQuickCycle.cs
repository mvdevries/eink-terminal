using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EinkTerminal.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261213205557_AddQuickCycle : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "QuickCycles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                Enabled = table.Column<bool>(type: "boolean", nullable: false),
                TimeoutSeconds = table.Column<int>(type: "integer", nullable: false),
                Index = table.Column<int>(type: "integer", nullable: false),
                LastPressAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuickCycles", x => x.Id);
                table.ForeignKey(
                    name: "FK_QuickCycles_Devices_DeviceId",
                    column: x => x.DeviceId,
                    principalTable: "Devices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "QuickCycleViews",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ViewId = table.Column<Guid>(type: "uuid", nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                QuickCycleId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuickCycleViews", x => x.Id);
                table.ForeignKey(
                    name: "FK_QuickCycleViews_QuickCycles_QuickCycleId",
                    column: x => x.QuickCycleId,
                    principalTable: "QuickCycles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_QuickCycleViews_View_ViewId",
                    column: x => x.ViewId,
                    principalTable: "View",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_QuickCycles_DeviceId",
            table: "QuickCycles",
            column: "DeviceId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_QuickCycleViews_QuickCycleId_ViewId",
            table: "QuickCycleViews",
            columns: new[] { "QuickCycleId", "ViewId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_QuickCycleViews_ViewId",
            table: "QuickCycleViews",
            column: "ViewId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "QuickCycleViews");

        migrationBuilder.DropTable(
            name: "QuickCycles");
    }
}
