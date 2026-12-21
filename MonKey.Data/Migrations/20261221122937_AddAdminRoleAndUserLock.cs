using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonKey.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminRoleAndUserLock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LockedByAdminOn",
                table: "AspNetUsers",
                type: "datetimeoffset",
                nullable: true,
                comment: "When an admin locked the user (null = not locked by an admin)");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { new Guid("5d0c1f0e-6b0a-4c57-9a55-2f1f3a7f8e21"), "b7a7f3c2-3a52-4f0e-8a53-0f6f0d9b1c44", "Admin", "ADMIN" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("5d0c1f0e-6b0a-4c57-9a55-2f1f3a7f8e21"));

            migrationBuilder.DropColumn(
                name: "LockedByAdminOn",
                table: "AspNetUsers");
        }
    }
}
