using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MonKey.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedCurrencies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Currencies",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { new Guid("0f67c06c-e090-4898-8a1f-230d3ecd4074"), "GBP", "Pound Sterling" },
                    { new Guid("23991ac6-ae94-48a1-97f2-65c74938e578"), "EUR", "Euro" },
                    { new Guid("7e6e976f-7a9e-485a-990d-cb2e21baa44f"), "USD", "US Dollar" },
                    { new Guid("c2003e10-42e9-46e5-a278-8cad7712ab12"), "RON", "Romanian Leu" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: new Guid("0f67c06c-e090-4898-8a1f-230d3ecd4074"));

            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: new Guid("23991ac6-ae94-48a1-97f2-65c74938e578"));

            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: new Guid("7e6e976f-7a9e-485a-990d-cb2e21baa44f"));

            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "Id",
                keyValue: new Guid("c2003e10-42e9-46e5-a278-8cad7712ab12"));
        }
    }
}
