using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Planner.Web.Migrations
{
    /// <inheritdoc />
    public partial class TimetableDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Blocks",
                type: "TEXT",
                nullable: false,
                defaultValue: "Lavender");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Blocks",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Color",
                table: "Blocks");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Blocks");
        }
    }
}
