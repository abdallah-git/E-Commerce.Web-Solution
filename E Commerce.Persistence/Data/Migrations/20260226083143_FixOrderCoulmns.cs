using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixOrderCoulmns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProductItemOrderd_ProductName",
                table: "OrderItem",
                newName: "Product_ProductName");

            migrationBuilder.RenameColumn(
                name: "ProductItemOrderd_ProductId",
                table: "OrderItem",
                newName: "Product_ProductId");

            migrationBuilder.RenameColumn(
                name: "ProductItemOrderd_PictureUrl",
                table: "OrderItem",
                newName: "Product_PictureUrl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Product_ProductName",
                table: "OrderItem",
                newName: "ProductItemOrderd_ProductName");

            migrationBuilder.RenameColumn(
                name: "Product_ProductId",
                table: "OrderItem",
                newName: "ProductItemOrderd_ProductId");

            migrationBuilder.RenameColumn(
                name: "Product_PictureUrl",
                table: "OrderItem",
                newName: "ProductItemOrderd_PictureUrl");
        }
    }
}
