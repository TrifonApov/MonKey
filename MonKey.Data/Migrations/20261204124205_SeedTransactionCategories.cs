using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MonKey.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedTransactionCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "IconUrl", "Name" },
                values: new object[,]
                {
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf01"), "", "Salary" },
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf02"), "", "Food" },
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf03"), "", "Housing" },
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf04"), "", "Transport" },
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf05"), "", "Utilities" },
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf06"), "", "Healthcare" },
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf07"), "", "Shopping" },
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf08"), "", "Leisure" },
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf09"), "", "Education" },
                    { new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf10"), "", "Other" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf01"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf02"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf03"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf04"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf05"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf06"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf07"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf08"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf09"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf10"));
        }
    }
}
