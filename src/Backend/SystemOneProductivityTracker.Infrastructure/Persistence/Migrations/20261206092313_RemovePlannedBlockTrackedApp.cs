using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemOneProductivityTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemovePlannedBlockTrackedApp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlannedBlockTrackedApp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_PlannedBlockTrackedApp_PlannedBlockId",
                table: "PlannedBlockTrackedApp",
                column: "PlannedBlockId");
        }
    }
}
