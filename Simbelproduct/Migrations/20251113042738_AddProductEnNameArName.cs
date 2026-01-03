using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Simbelproduct.Migrations
{
    /// <inheritdoc />
    public partial class AddProductEnNameArName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Product",
                newName: "NameEn");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Category",
                newName: "NameEn");

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Product",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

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
                table: "Product");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Category");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "Product",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "Category",
                newName: "Name");
        }
    }
}
