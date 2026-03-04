using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAddressFirstName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_DeliveryMethod_DeliveryMethodId",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Address_Firsname",
                table: "Order");

            migrationBuilder.RenameColumn(
                name: "DeliveryMethodId",
                table: "Order",
                newName: "DeliveryMethodID");

            migrationBuilder.RenameIndex(
                name: "IX_Order_DeliveryMethodId",
                table: "Order",
                newName: "IX_Order_DeliveryMethodID");

            migrationBuilder.AddColumn<string>(
                name: "Address_FirstName",
                table: "Order",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_DeliveryMethod_DeliveryMethodID",
                table: "Order",
                column: "DeliveryMethodID",
                principalTable: "DeliveryMethod",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Order_DeliveryMethod_DeliveryMethodID",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "Address_FirstName",
                table: "Order");

            migrationBuilder.RenameColumn(
                name: "DeliveryMethodID",
                table: "Order",
                newName: "DeliveryMethodId");

            migrationBuilder.RenameIndex(
                name: "IX_Order_DeliveryMethodID",
                table: "Order",
                newName: "IX_Order_DeliveryMethodId");

            migrationBuilder.AddColumn<string>(
                name: "Address_Firsname",
                table: "Order",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Order_DeliveryMethod_DeliveryMethodId",
                table: "Order",
                column: "DeliveryMethodId",
                principalTable: "DeliveryMethod",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
