using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonKey.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "Categories",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                comment: "Category Owner's ID");

            // Categories used to be global. Give each one an owner:
            //  - used by one user            -> it becomes theirs
            //  - used by several users       -> the first keeps it, every other user gets a copy
            //                                   and their transactions move to that copy
            //  - not used by any transaction -> deleted
            // Then merge same-name duplicates per user and type, so the unique index can be created.
            // EXEC: compiled only when it runs, after the OwnerId column exists (also when run as a script).
            migrationBuilder.Sql(@"EXEC(N'
SELECT p.CategoryId,
       p.OwnerId,
       ROW_NUMBER() OVER (PARTITION BY p.CategoryId ORDER BY p.OwnerId) AS Rn,
       NEWID() AS NewCategoryId
INTO #CategoryOwners
FROM (SELECT DISTINCT t.CategoryId, a.OwnerId
      FROM Transactions t
      JOIN Accounts a ON a.Id = t.AccountId
      WHERE t.CategoryId IS NOT NULL) AS p;

UPDATE c
SET c.OwnerId = co.OwnerId
FROM Categories c
JOIN #CategoryOwners co ON co.CategoryId = c.Id AND co.Rn = 1;

INSERT INTO Categories (Id, Name, CategoryType, IconId, OwnerId)
SELECT co.NewCategoryId, c.Name, c.CategoryType, c.IconId, co.OwnerId
FROM #CategoryOwners co
JOIN Categories c ON c.Id = co.CategoryId
WHERE co.Rn > 1;

UPDATE t
SET t.CategoryId = co.NewCategoryId
FROM Transactions t
JOIN Accounts a ON a.Id = t.AccountId
JOIN #CategoryOwners co ON co.CategoryId = t.CategoryId AND co.OwnerId = a.OwnerId
WHERE co.Rn > 1;

DELETE FROM Categories
WHERE OwnerId = ''00000000-0000-0000-0000-000000000000'';

WITH Duplicates AS (
    SELECT Id, FIRST_VALUE(Id) OVER (PARTITION BY OwnerId, CategoryType, Name ORDER BY Id) AS KeepId
    FROM Categories)
UPDATE t
SET t.CategoryId = d.KeepId
FROM Transactions t
JOIN Duplicates d ON d.Id = t.CategoryId
WHERE d.Id <> d.KeepId;

WITH Duplicates AS (
    SELECT Id, FIRST_VALUE(Id) OVER (PARTITION BY OwnerId, CategoryType, Name ORDER BY Id) AS KeepId
    FROM Categories)
DELETE c
FROM Categories c
JOIN Duplicates d ON d.Id = c.Id
WHERE d.Id <> d.KeepId;

DROP TABLE #CategoryOwners;
')");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_OwnerId_CategoryType_Name",
                table: "Categories",
                columns: new[] { "OwnerId", "CategoryType", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_AspNetUsers_OwnerId",
                table: "Categories",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Categories become global again. Deleted unused categories are not brought back,
            // and per-user copies stay as separate categories.
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_AspNetUsers_OwnerId",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_OwnerId_CategoryType_Name",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Categories");
        }
    }
}
