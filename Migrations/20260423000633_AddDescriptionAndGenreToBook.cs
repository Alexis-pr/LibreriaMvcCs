using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminLibrary.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionAndGenreToBook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "stock",
                table: "Books",
                newName: "Stock");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Books",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "genre",
                table: "Books",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "genre",
                table: "Books");

            migrationBuilder.RenameColumn(
                name: "Stock",
                table: "Books",
                newName: "stock");
        }
    }
}
