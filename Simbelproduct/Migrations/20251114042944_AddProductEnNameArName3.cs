using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Simbelproduct.Migrations
{
    /// <inheritdoc />
    public partial class AddProductEnNameArName3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResourcesPath",
                table: "Category");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Category",
                newName: "NameEn");

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Category",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Category");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "Category",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "ResourcesPath",
                table: "Category",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
