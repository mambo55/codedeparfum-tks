using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDeParfum.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddModeratorDescriptionAndIsProcessedToSuggestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsProcessed",
                table: "PerfumeSuggestions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ModeratorDescription",
                table: "PerfumeSuggestions",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsProcessed",
                table: "PerfumeSuggestions");

            migrationBuilder.DropColumn(
                name: "ModeratorDescription",
                table: "PerfumeSuggestions");
        }
    }
}
