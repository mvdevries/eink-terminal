using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EinkTerminal.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261214211545_SystemScreensAndRetentionHours : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IdleMessage",
            table: "SystemSettings");

        migrationBuilder.RenameColumn(
            name: "RetentionDays",
            table: "SystemSettings",
            newName: "RetentionHours");

        migrationBuilder.Sql(
            "UPDATE \"SystemSettings\" SET \"RetentionHours\" = LEAST(GREATEST(\"RetentionHours\", 1) * 24, 720);");

        migrationBuilder.AddColumn<Guid>(
            name: "NothingScheduledScreenViewId",
            table: "SystemSettings",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SleepScreenViewId",
            table: "SystemSettings",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_SystemSettings_NothingScheduledScreenViewId",
            table: "SystemSettings",
            column: "NothingScheduledScreenViewId");

        migrationBuilder.CreateIndex(
            name: "IX_SystemSettings_SleepScreenViewId",
            table: "SystemSettings",
            column: "SleepScreenViewId");

        migrationBuilder.AddForeignKey(
            name: "FK_SystemSettings_View_NothingScheduledScreenViewId",
            table: "SystemSettings",
            column: "NothingScheduledScreenViewId",
            principalTable: "View",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);

        migrationBuilder.AddForeignKey(
            name: "FK_SystemSettings_View_SleepScreenViewId",
            table: "SystemSettings",
            column: "SleepScreenViewId",
            principalTable: "View",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SystemSettings_View_NothingScheduledScreenViewId",
            table: "SystemSettings");

        migrationBuilder.DropForeignKey(
            name: "FK_SystemSettings_View_SleepScreenViewId",
            table: "SystemSettings");

        migrationBuilder.DropIndex(
            name: "IX_SystemSettings_NothingScheduledScreenViewId",
            table: "SystemSettings");

        migrationBuilder.DropIndex(
            name: "IX_SystemSettings_SleepScreenViewId",
            table: "SystemSettings");

        migrationBuilder.DropColumn(
            name: "NothingScheduledScreenViewId",
            table: "SystemSettings");

        migrationBuilder.DropColumn(
            name: "SleepScreenViewId",
            table: "SystemSettings");

        migrationBuilder.RenameColumn(
            name: "RetentionHours",
            table: "SystemSettings",
            newName: "RetentionDays");

        migrationBuilder.Sql(
            "UPDATE \"SystemSettings\" SET \"RetentionDays\" = GREATEST(CEIL(\"RetentionDays\" / 24.0)::integer, 1);");

        migrationBuilder.AddColumn<string>(
            name: "IdleMessage",
            table: "SystemSettings",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "No slide scheduled");
    }
}
