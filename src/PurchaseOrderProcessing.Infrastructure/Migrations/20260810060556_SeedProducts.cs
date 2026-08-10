using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PurchaseOrderProcessing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedAt", "Description", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop para uso general", true, "Laptop", 15000.00m, 10 },
                    { 2, new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Teclado mecánico USB", true, "Teclado Mecánico", 1200.00m, 25 },
                    { 3, new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Mouse óptico inalámbrico", true, "Mouse", 650.00m, 30 },
                    { 4, new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Monitor Full HD 24 pulgadas", true, "Monitor", 4200.00m, 12 },
                    { 5, new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Audífonos con micrófono", true, "Audífonos", 950.00m, 20 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
