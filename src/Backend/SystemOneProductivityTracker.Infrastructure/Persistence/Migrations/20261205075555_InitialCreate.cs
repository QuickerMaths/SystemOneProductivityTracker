using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SystemOneProductivityTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppCategories",
                columns: table => new
                {
                    AppCategoryId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsProductive = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ColorHex = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false, defaultValue: "#3B82F6"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppCategories", x => x.AppCategoryId);
                    table.ForeignKey(
                        name: "FK_AppCategories_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlannedBlocks",
                columns: table => new
                {
                    PlannedBlockId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    RecurrenceType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "None"),
                    RecurrenceDays = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    RepeatUntil = table.Column<DateOnly>(type: "date", nullable: true),
                    StrictMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlannedBlocks", x => x.PlannedBlockId);
                    table.CheckConstraint("CK_PlannedBlocks_RecurrenceDays", "([RecurrenceType] = 'Weekly' AND [RecurrenceDays] BETWEEN 1 AND 127) OR ([RecurrenceType] <> 'Weekly' AND [RecurrenceDays] = 0)");
                    table.CheckConstraint("CK_PlannedBlocks_RecurrenceType", "[RecurrenceType] IN ('None', 'Daily', 'Weekly')");
                    table.CheckConstraint("CK_PlannedBlocks_RepeatUntil", "[RepeatUntil] IS NULL OR ([RecurrenceType] <> 'None' AND [RepeatUntil] >= [StartDate])");
                    table.CheckConstraint("CK_PlannedBlocks_Times", "[StartTime] <> [EndTime]");
                    table.ForeignKey(
                        name: "FK_PlannedBlocks_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrackedApps",
                columns: table => new
                {
                    TrackedAppId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ProcessName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsAlwaysAllowed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CategorySource = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CategoryConfidence = table.Column<double>(type: "float", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AppCategoryId = table.Column<string>(type: "nvarchar(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackedApps", x => x.TrackedAppId);
                    table.ForeignKey(
                        name: "FK_TrackedApps_AppCategories_AppCategoryId",
                        column: x => x.AppCategoryId,
                        principalTable: "AppCategories",
                        principalColumn: "AppCategoryId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TrackedApps_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AppCategoryPlannedBlock",
                columns: table => new
                {
                    AllowedCategoriesAppCategoryId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PlannedBlockId = table.Column<string>(type: "nvarchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppCategoryPlannedBlock", x => new { x.AllowedCategoriesAppCategoryId, x.PlannedBlockId });
                    table.ForeignKey(
                        name: "FK_AppCategoryPlannedBlock_AppCategories_AllowedCategoriesAppCategoryId",
                        column: x => x.AllowedCategoriesAppCategoryId,
                        principalTable: "AppCategories",
                        principalColumn: "AppCategoryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppCategoryPlannedBlock_PlannedBlocks_PlannedBlockId",
                        column: x => x.PlannedBlockId,
                        principalTable: "PlannedBlocks",
                        principalColumn: "PlannedBlockId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ActivitySessions",
                columns: table => new
                {
                    ActivitySessionId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    WindowTitle = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    DurationSeconds = table.Column<int>(type: "int", nullable: false, computedColumnSql: "DATEDIFF(SECOND, [StartedAt], [EndedAt])", stored: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TrackedAppId = table.Column<string>(type: "nvarchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitySessions", x => x.ActivitySessionId);
                    table.ForeignKey(
                        name: "FK_ActivitySessions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ActivitySessions_TrackedApps_TrackedAppId",
                        column: x => x.TrackedAppId,
                        principalTable: "TrackedApps",
                        principalColumn: "TrackedAppId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BlockEvents",
                columns: table => new
                {
                    BlockEventId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    ActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NotificationShown = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PlannedBlockId = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    TrackedAppId = table.Column<string>(type: "nvarchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlockEvents", x => x.BlockEventId);
                    table.ForeignKey(
                        name: "FK_BlockEvents_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BlockEvents_PlannedBlocks_PlannedBlockId",
                        column: x => x.PlannedBlockId,
                        principalTable: "PlannedBlocks",
                        principalColumn: "PlannedBlockId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BlockEvents_TrackedApps_TrackedAppId",
                        column: x => x.TrackedAppId,
                        principalTable: "TrackedApps",
                        principalColumn: "TrackedAppId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlannedBlockTrackedApp",
                columns: table => new
                {
                    AllowedAppsTrackedAppId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    PlannedBlockId = table.Column<string>(type: "nvarchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlannedBlockTrackedApp", x => new { x.AllowedAppsTrackedAppId, x.PlannedBlockId });
                    table.ForeignKey(
                        name: "FK_PlannedBlockTrackedApp_PlannedBlocks_PlannedBlockId",
                        column: x => x.PlannedBlockId,
                        principalTable: "PlannedBlocks",
                        principalColumn: "PlannedBlockId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlannedBlockTrackedApp_TrackedApps_AllowedAppsTrackedAppId",
                        column: x => x.AllowedAppsTrackedAppId,
                        principalTable: "TrackedApps",
                        principalColumn: "TrackedAppId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AppCategories",
                columns: new[] { "AppCategoryId", "ColorHex", "IsProductive", "Name", "UserId" },
                values: new object[,]
                {
                    { "00000000-0000-0000-0000-000000000001", "#3B82F6", true, "Programowanie", null },
                    { "00000000-0000-0000-0000-000000000002", "#10B981", true, "Nauka", null },
                    { "00000000-0000-0000-0000-000000000003", "#6366F1", true, "Biuro", null }
                });

            migrationBuilder.InsertData(
                table: "AppCategories",
                columns: new[] { "AppCategoryId", "ColorHex", "Name", "UserId" },
                values: new object[,]
                {
                    { "00000000-0000-0000-0000-000000000004", "#F59E0B", "Komunikacja", null },
                    { "00000000-0000-0000-0000-000000000005", "#06B6D4", "Przeglądarka", null },
                    { "00000000-0000-0000-0000-000000000006", "#EF4444", "Gry", null },
                    { "00000000-0000-0000-0000-000000000007", "#EC4899", "Rozrywka", null },
                    { "00000000-0000-0000-0000-000000000008", "#6B7280", "System", null },
                    { "00000000-0000-0000-0000-000000000009", "#9CA3AF", "Inne", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActivitySessions_TrackedAppId",
                table: "ActivitySessions",
                column: "TrackedAppId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivitySessions_UserId_StartedAt",
                table: "ActivitySessions",
                columns: new[] { "UserId", "StartedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AppCategories_UserId",
                table: "AppCategories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppCategoryPlannedBlock_PlannedBlockId",
                table: "AppCategoryPlannedBlock",
                column: "PlannedBlockId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BlockEvents_PlannedBlockId",
                table: "BlockEvents",
                column: "PlannedBlockId");

            migrationBuilder.CreateIndex(
                name: "IX_BlockEvents_TrackedAppId",
                table: "BlockEvents",
                column: "TrackedAppId");

            migrationBuilder.CreateIndex(
                name: "IX_BlockEvents_UserId_OccurredAt",
                table: "BlockEvents",
                columns: new[] { "UserId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PlannedBlocks_UserId",
                table: "PlannedBlocks",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PlannedBlockTrackedApp_PlannedBlockId",
                table: "PlannedBlockTrackedApp",
                column: "PlannedBlockId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackedApps_AppCategoryId",
                table: "TrackedApps",
                column: "AppCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackedApps_UserId_ProcessName",
                table: "TrackedApps",
                columns: new[] { "UserId", "ProcessName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivitySessions");

            migrationBuilder.DropTable(
                name: "AppCategoryPlannedBlock");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "BlockEvents");

            migrationBuilder.DropTable(
                name: "PlannedBlockTrackedApp");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "PlannedBlocks");

            migrationBuilder.DropTable(
                name: "TrackedApps");

            migrationBuilder.DropTable(
                name: "AppCategories");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
