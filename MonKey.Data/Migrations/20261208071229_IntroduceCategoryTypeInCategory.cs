using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonKey.Data.Migrations
{
    /// <inheritdoc />
    public partial class IntroduceCategoryTypeInCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoryType",
                table: "Categories",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                comment: "Category's Type(Income/Outcome)");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf01"),
                column: "CategoryType",
                value: "Income");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf02"),
                column: "CategoryType",
                value: "Outcome");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf03"),
                column: "CategoryType",
                value: "Outcome");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf04"),
                column: "CategoryType",
                value: "Outcome");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf05"),
                column: "CategoryType",
                value: "Outcome");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf06"),
                column: "CategoryType",
                value: "Outcome");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf07"),
                column: "CategoryType",
                value: "Outcome");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf08"),
                column: "CategoryType",
                value: "Outcome");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf09"),
                column: "CategoryType",
                value: "Outcome");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf10"),
                column: "CategoryType",
                value: "Outcome");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Categories_CategoryType",
                table: "Categories",
                sql: "[CategoryType] IN (N'Income', N'Outcome')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Categories_CategoryType",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "CategoryType",
                table: "Categories");
        }
    }
}
