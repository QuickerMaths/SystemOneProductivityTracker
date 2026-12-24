using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemOneProductivityTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPlannedBlockDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppCategoryPlannedBlock_PlannedBlocks_PlannedBlockId",
                table: "AppCategoryPlannedBlock");

            migrationBuilder.RenameColumn(
                name: "PlannedBlockId",
                table: "AppCategoryPlannedBlock",
                newName: "PlannedBlocksPlannedBlockId");

            migrationBuilder.RenameIndex(
                name: "IX_AppCategoryPlannedBlock_PlannedBlockId",
                table: "AppCategoryPlannedBlock",
                newName: "IX_AppCategoryPlannedBlock_PlannedBlocksPlannedBlockId");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "PlannedBlocks",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_AppCategoryPlannedBlock_PlannedBlocks_PlannedBlocksPlannedBlockId",
                table: "AppCategoryPlannedBlock",
                column: "PlannedBlocksPlannedBlockId",
                principalTable: "PlannedBlocks",
                principalColumn: "PlannedBlockId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppCategoryPlannedBlock_PlannedBlocks_PlannedBlocksPlannedBlockId",
                table: "AppCategoryPlannedBlock");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "PlannedBlocks");

            migrationBuilder.RenameColumn(
                name: "PlannedBlocksPlannedBlockId",
                table: "AppCategoryPlannedBlock",
                newName: "PlannedBlockId");

            migrationBuilder.RenameIndex(
                name: "IX_AppCategoryPlannedBlock_PlannedBlocksPlannedBlockId",
                table: "AppCategoryPlannedBlock",
                newName: "IX_AppCategoryPlannedBlock_PlannedBlockId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppCategoryPlannedBlock_PlannedBlocks_PlannedBlockId",
                table: "AppCategoryPlannedBlock",
                column: "PlannedBlockId",
                principalTable: "PlannedBlocks",
                principalColumn: "PlannedBlockId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
