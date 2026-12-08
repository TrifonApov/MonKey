using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonKey.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReSeedIconsAgain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("06bc51d0-70a3-461d-a822-ee644ee67632"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/utilities.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("06d6043a-9afb-44a7-acff-353a46a2c1a0"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/shopping.svg");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("12438a1d-7b06-4ef1-ae30-763620105031"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/salary.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("22f1a612-90a4-48b3-9e2b-fb52f39ac11b"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/books.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("5bd788c6-db2c-4d19-9849-5d839495cf11"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/video-recorder.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("845bb694-d6c2-4efd-9891-c328b2037634"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/theater-masks.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("99f2d9ce-7887-4cfc-bc8c-315b16b29376"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/transportation.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("9f72dae8-197d-4529-bbfd-532071d146c0"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/house.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("a74df08c-86a4-4079-95ae-9ff14a65fb32"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/files.txt");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("dcd6cc38-f6e2-40d1-8aa0-d00cc9d27311"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/save-money.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("df167302-d411-44a5-bd48-0db61f4c07d8"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/food.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("f044b82d-77d2-4243-afd0-304c3053f7d1"),
                column: "Url",
                value: "https://localhost:7000/images/icons/temp/pills.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("06bc51d0-70a3-461d-a822-ee644ee67632"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/utilities.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("06d6043a-9afb-44a7-acff-353a46a2c1a0"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/shopping.svg");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("12438a1d-7b06-4ef1-ae30-763620105031"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/salary.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("22f1a612-90a4-48b3-9e2b-fb52f39ac11b"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/books.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("5bd788c6-db2c-4d19-9849-5d839495cf11"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/video-recorder.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("845bb694-d6c2-4efd-9891-c328b2037634"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/theater-masks.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("99f2d9ce-7887-4cfc-bc8c-315b16b29376"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/transportation.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("9f72dae8-197d-4529-bbfd-532071d146c0"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/house.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("a74df08c-86a4-4079-95ae-9ff14a65fb32"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/files.txt");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("dcd6cc38-f6e2-40d1-8aa0-d00cc9d27311"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/save-money.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("df167302-d411-44a5-bd48-0db61f4c07d8"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/food.png");

            migrationBuilder.UpdateData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("f044b82d-77d2-4243-afd0-304c3053f7d1"),
                column: "Url",
                value: "https://localhost:7000/icons/temp/pills.png");
        }
    }
}
