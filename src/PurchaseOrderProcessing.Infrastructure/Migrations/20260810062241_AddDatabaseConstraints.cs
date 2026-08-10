using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PurchaseOrderProcessing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Product_Price_NonNegative",
                table: "Products",
                sql: "[Price] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Product_Stock_NonNegative",
                table: "Products",
                sql: "[Stock] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OrderDetail_Quantity_Positive",
                table: "OrderDetails",
                sql: "[Quantity] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OrderDetail_Subtotal_NonNegative",
                table: "OrderDetails",
                sql: "[Subtotal] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_OrderDetail_UnitPrice_NonNegative",
                table: "OrderDetails",
                sql: "[UnitPrice] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Product_Price_NonNegative",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Product_Stock_NonNegative",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OrderDetail_Quantity_Positive",
                table: "OrderDetails");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OrderDetail_Subtotal_NonNegative",
                table: "OrderDetails");

            migrationBuilder.DropCheckConstraint(
                name: "CK_OrderDetail_UnitPrice_NonNegative",
                table: "OrderDetails");
        }
    }
}
