using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EinkTerminal.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261212115622_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ApiTokens",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                KeyId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ProtectedSecret = table.Column<string>(type: "text", nullable: false),
                LastUsedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApiTokens", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Apps",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Slug = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Path = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                Manifest = table.Column<JsonDocument>(type: "jsonb", nullable: false),
                Version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                LastError = table.Column<string>(type: "text", nullable: true),
                Settings = table.Column<JsonDocument>(type: "jsonb", nullable: true),
                Source_ImportedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Source_OriginalFileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Source_Type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Apps", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DataProtectionKeys",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FriendlyName = table.Column<string>(type: "text", nullable: true),
                Xml = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Devices",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                MacAddress = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Model = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                ScheduleId = table.Column<Guid>(type: "uuid", nullable: true),
                LastSeenAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Pairing_AccessToken = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Pairing_FriendlyId = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Pairing_Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Status_BatteryPercent = table.Column<int>(type: "integer", nullable: true),
                Status_FirmwareVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                Status_RefreshRateSeconds = table.Column<int>(type: "integer", nullable: true),
                Status_SleepUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Status_WifiRssi = table.Column<int>(type: "integer", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Devices", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SystemSettings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RefreshMinSeconds = table.Column<int>(type: "integer", nullable: false),
                RefreshMaxSeconds = table.Column<int>(type: "integer", nullable: false),
                RetentionDays = table.Column<int>(type: "integer", nullable: false),
                IdleMessage = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                TimeZone = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SystemSettings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppDataCaches",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AppId = table.Column<Guid>(type: "uuid", nullable: false),
                SettingsHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Data = table.Column<JsonDocument>(type: "jsonb", nullable: false),
                FetchedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppDataCaches", x => x.Id);
                table.ForeignKey(
                    name: "FK_AppDataCaches_Apps_AppId",
                    column: x => x.AppId,
                    principalTable: "Apps",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppSecret",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ProtectedValue = table.Column<string>(type: "text", nullable: false),
                AppId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppSecret", x => x.Id);
                table.ForeignKey(
                    name: "FK_AppSecret_Apps_AppId",
                    column: x => x.AppId,
                    principalTable: "Apps",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "View",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Template = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Entry = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                AppId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_View", x => x.Id);
                table.ForeignKey(
                    name: "FK_View_Apps_AppId",
                    column: x => x.AppId,
                    principalTable: "Apps",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "DeviceLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                Timestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Level = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Message = table.Column<string>(type: "text", nullable: false),
                Payload = table.Column<JsonDocument>(type: "jsonb", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeviceLogs", x => x.Id);
                table.ForeignKey(
                    name: "FK_DeviceLogs_Devices_DeviceId",
                    column: x => x.DeviceId,
                    principalTable: "Devices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Schedules",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Schedules", x => x.Id);
                table.ForeignKey(
                    name: "FK_Schedules_Devices_DeviceId",
                    column: x => x.DeviceId,
                    principalTable: "Devices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Renders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ViewId = table.Column<Guid>(type: "uuid", nullable: true),
                SlideViewId = table.Column<Guid>(type: "uuid", nullable: true),
                Width = table.Column<int>(type: "integer", nullable: false),
                Height = table.Column<int>(type: "integer", nullable: false),
                ImagePath = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                ContentHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Filename = table.Column<string>(type: "character varying(31)", maxLength: 31, nullable: false),
                DurationMs = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Error = table.Column<string>(type: "text", nullable: true),
                ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Renders", x => x.Id);
                table.ForeignKey(
                    name: "FK_Renders_View_ViewId",
                    column: x => x.ViewId,
                    principalTable: "View",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "DayPlans",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ScheduleId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DayPlans", x => x.Id);
                table.ForeignKey(
                    name: "FK_DayPlans_Schedules_ScheduleId",
                    column: x => x.ScheduleId,
                    principalTable: "Schedules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Blocks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Start = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                End = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                IntervalSeconds = table.Column<int>(type: "integer", nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                Rotation = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                DayPlanId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Blocks", x => x.Id);
                table.ForeignKey(
                    name: "FK_Blocks_DayPlans_DayPlanId",
                    column: x => x.DayPlanId,
                    principalTable: "DayPlans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ScheduleDays",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Weekday = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                DayPlanId = table.Column<Guid>(type: "uuid", nullable: false),
                ScheduleId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ScheduleDays", x => x.Id);
                table.ForeignKey(
                    name: "FK_ScheduleDays_DayPlans_DayPlanId",
                    column: x => x.DayPlanId,
                    principalTable: "DayPlans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ScheduleDays_Schedules_ScheduleId",
                    column: x => x.ScheduleId,
                    principalTable: "Schedules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Slides",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                Layout = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                BlockId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Slides", x => x.Id);
                table.ForeignKey(
                    name: "FK_Slides_Blocks_BlockId",
                    column: x => x.BlockId,
                    principalTable: "Blocks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SlideViews",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Position = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                ViewId = table.Column<Guid>(type: "uuid", nullable: false),
                Settings = table.Column<JsonDocument>(type: "jsonb", nullable: true),
                SlideId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SlideViews", x => x.Id);
                table.ForeignKey(
                    name: "FK_SlideViews_Slides_SlideId",
                    column: x => x.SlideId,
                    principalTable: "Slides",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SlideViews_View_ViewId",
                    column: x => x.ViewId,
                    principalTable: "View",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ApiTokens_KeyId",
            table: "ApiTokens",
            column: "KeyId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AppDataCaches_AppId_SettingsHash",
            table: "AppDataCaches",
            columns: new[] { "AppId", "SettingsHash" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Apps_Slug",
            table: "Apps",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AppSecret_AppId_Key",
            table: "AppSecret",
            columns: new[] { "AppId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Blocks_DayPlanId",
            table: "Blocks",
            column: "DayPlanId");

        migrationBuilder.CreateIndex(
            name: "IX_DayPlans_ScheduleId",
            table: "DayPlans",
            column: "ScheduleId");

        migrationBuilder.CreateIndex(
            name: "IX_DeviceLogs_DeviceId_Timestamp",
            table: "DeviceLogs",
            columns: new[] { "DeviceId", "Timestamp" });

        migrationBuilder.CreateIndex(
            name: "IX_Devices_MacAddress",
            table: "Devices",
            column: "MacAddress",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Renders_ContentHash",
            table: "Renders",
            column: "ContentHash");

        migrationBuilder.CreateIndex(
            name: "IX_Renders_CreatedAt",
            table: "Renders",
            column: "CreatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_Renders_ExpiresAt",
            table: "Renders",
            column: "ExpiresAt");

        migrationBuilder.CreateIndex(
            name: "IX_Renders_ViewId",
            table: "Renders",
            column: "ViewId");

        migrationBuilder.CreateIndex(
            name: "IX_ScheduleDays_DayPlanId",
            table: "ScheduleDays",
            column: "DayPlanId");

        migrationBuilder.CreateIndex(
            name: "IX_ScheduleDays_ScheduleId_Weekday",
            table: "ScheduleDays",
            columns: new[] { "ScheduleId", "Weekday" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Schedules_DeviceId",
            table: "Schedules",
            column: "DeviceId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Slides_BlockId",
            table: "Slides",
            column: "BlockId");

        migrationBuilder.CreateIndex(
            name: "IX_SlideViews_SlideId",
            table: "SlideViews",
            column: "SlideId");

        migrationBuilder.CreateIndex(
            name: "IX_SlideViews_ViewId",
            table: "SlideViews",
            column: "ViewId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_View_AppId_Key",
            table: "View",
            columns: new[] { "AppId", "Key" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ApiTokens");

        migrationBuilder.DropTable(
            name: "AppDataCaches");

        migrationBuilder.DropTable(
            name: "AppSecret");

        migrationBuilder.DropTable(
            name: "DataProtectionKeys");

        migrationBuilder.DropTable(
            name: "DeviceLogs");

        migrationBuilder.DropTable(
            name: "Renders");

        migrationBuilder.DropTable(
            name: "ScheduleDays");

        migrationBuilder.DropTable(
            name: "SlideViews");

        migrationBuilder.DropTable(
            name: "SystemSettings");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Slides");

        migrationBuilder.DropTable(
            name: "View");

        migrationBuilder.DropTable(
            name: "Blocks");

        migrationBuilder.DropTable(
            name: "Apps");

        migrationBuilder.DropTable(
            name: "DayPlans");

        migrationBuilder.DropTable(
            name: "Schedules");

        migrationBuilder.DropTable(
            name: "Devices");
    }
}
