using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nevora_API.Migrations
{
    /// <inheritdoc />
    public partial class SyncPaymentsAndIsRead : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Booking_ID",
                table: "Payments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "Property_ID",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "Is_Read",
                table: "Messages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Property_ID",
                table: "Payments",
                column: "Property_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Properties_Property_ID",
                table: "Payments",
                column: "Property_ID",
                principalTable: "Properties",
                principalColumn: "Property_ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Properties_Property_ID",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_Property_ID",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Property_ID",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Is_Read",
                table: "Messages");

            migrationBuilder.AlterColumn<int>(
                name: "Booking_ID",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
