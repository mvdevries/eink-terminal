using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EinkTerminal.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261213192951_MultipleDayPlansPerWeekday : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_ScheduleDays_ScheduleId_Weekday",
            table: "ScheduleDays");

        migrationBuilder.CreateIndex(
            name: "IX_ScheduleDays_ScheduleId_Weekday_DayPlanId",
            table: "ScheduleDays",
            columns: new[] { "ScheduleId", "Weekday", "DayPlanId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_ScheduleDays_ScheduleId_Weekday_DayPlanId",
            table: "ScheduleDays");

        migrationBuilder.CreateIndex(
            name: "IX_ScheduleDays_ScheduleId_Weekday",
            table: "ScheduleDays",
            columns: new[] { "ScheduleId", "Weekday" },
            unique: true);
    }
}
