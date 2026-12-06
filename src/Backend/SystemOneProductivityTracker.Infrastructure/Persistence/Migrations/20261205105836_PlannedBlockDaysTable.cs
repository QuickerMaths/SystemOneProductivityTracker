using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemOneProductivityTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PlannedBlockDaysTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_PlannedBlocks_RecurrenceDays",
                table: "PlannedBlocks");

            migrationBuilder.DropColumn(
                name: "RecurrenceDays",
                table: "PlannedBlocks");

            migrationBuilder.CreateTable(
                name: "PlannedBlockDays",
                columns: table => new
                {
                    PlannedBlockId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    DayOfWeek = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlannedBlockDays", x => new { x.PlannedBlockId, x.DayOfWeek });
                    table.CheckConstraint("CK_PlannedBlockDays_DayOfWeek", "[DayOfWeek] BETWEEN 0 AND 6");
                    table.ForeignKey(
                        name: "FK_PlannedBlockDays_PlannedBlocks_PlannedBlockId",
                        column: x => x.PlannedBlockId,
                        principalTable: "PlannedBlocks",
                        principalColumn: "PlannedBlockId",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlannedBlockDays");

            migrationBuilder.AddColumn<int>(
                name: "RecurrenceDays",
                table: "PlannedBlocks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_PlannedBlocks_RecurrenceDays",
                table: "PlannedBlocks",
                sql: "([RecurrenceType] = 'Weekly' AND [RecurrenceDays] BETWEEN 1 AND 127) OR ([RecurrenceType] <> 'Weekly' AND [RecurrenceDays] = 0)");
        }
    }
}
