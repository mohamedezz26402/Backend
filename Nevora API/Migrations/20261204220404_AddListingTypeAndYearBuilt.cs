using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nevora_API.Migrations
{
    /// <inheritdoc />
    public partial class AddListingTypeAndYearBuilt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Listing_Type",
                table: "Properties",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Year_Built",
                table: "Properties",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Listing_Type",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "Year_Built",
                table: "Properties");
        }
    }
}
