using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Assesment12_Gruoping.Migrations
{
    /// <inheritdoc />
    public partial class Initiator3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedOn", "CustomerName", "TotalAmount" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 18, 10, 0, 0, 0, DateTimeKind.Unspecified), "John", 1000m },
                    { 2, new DateTime(2025, 8, 18, 11, 0, 0, 0, DateTimeKind.Unspecified), "John", 3000m },
                    { 3, new DateTime(2025, 8, 18, 12, 0, 0, 0, DateTimeKind.Unspecified), "Mary", 3500m },
                    { 4, new DateTime(2025, 8, 18, 13, 0, 0, 0, DateTimeKind.Unspecified), "Steve", 2000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
