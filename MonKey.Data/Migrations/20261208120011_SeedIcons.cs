using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MonKey.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedIcons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Icon",
                columns: new[] { "Id", "Name", "Url" },
                values: new object[,]
                {
                    { new Guid("06bc51d0-70a3-461d-a822-ee644ee67632"), "Utilities", "/icons/temp/utilities.png" },
                    { new Guid("06d6043a-9afb-44a7-acff-353a46a2c1a0"), "Shopping", "/icons/temp/shopping.svg" },
                    { new Guid("12438a1d-7b06-4ef1-ae30-763620105031"), "Salary", "/icons/temp/salary.png" },
                    { new Guid("22f1a612-90a4-48b3-9e2b-fb52f39ac11b"), "Books", "/icons/temp/books.png" },
                    { new Guid("5bd788c6-db2c-4d19-9849-5d839495cf11"), "Video Recorder", "/icons/temp/video-recorder.png" },
                    { new Guid("845bb694-d6c2-4efd-9891-c328b2037634"), "Theater Masks", "/icons/temp/theater-masks.png" },
                    { new Guid("99f2d9ce-7887-4cfc-bc8c-315b16b29376"), "Transportation", "/icons/temp/transportation.png" },
                    { new Guid("9f72dae8-197d-4529-bbfd-532071d146c0"), "House", "/icons/temp/house.png" },
                    { new Guid("a74df08c-86a4-4079-95ae-9ff14a65fb32"), "Files", "/icons/temp/files.txt" },
                    { new Guid("dcd6cc38-f6e2-40d1-8aa0-d00cc9d27311"), "Save Money", "/icons/temp/save-money.png" },
                    { new Guid("df167302-d411-44a5-bd48-0db61f4c07d8"), "Food", "/icons/temp/food.png" },
                    { new Guid("f044b82d-77d2-4243-afd0-304c3053f7d1"), "Pills", "/icons/temp/pills.png" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("06bc51d0-70a3-461d-a822-ee644ee67632"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("06d6043a-9afb-44a7-acff-353a46a2c1a0"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("12438a1d-7b06-4ef1-ae30-763620105031"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("22f1a612-90a4-48b3-9e2b-fb52f39ac11b"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("5bd788c6-db2c-4d19-9849-5d839495cf11"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("845bb694-d6c2-4efd-9891-c328b2037634"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("99f2d9ce-7887-4cfc-bc8c-315b16b29376"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("9f72dae8-197d-4529-bbfd-532071d146c0"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("a74df08c-86a4-4079-95ae-9ff14a65fb32"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("dcd6cc38-f6e2-40d1-8aa0-d00cc9d27311"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("df167302-d411-44a5-bd48-0db61f4c07d8"));

            migrationBuilder.DeleteData(
                table: "Icon",
                keyColumn: "Id",
                keyValue: new Guid("f044b82d-77d2-4243-afd0-304c3053f7d1"));
        }
    }
}
