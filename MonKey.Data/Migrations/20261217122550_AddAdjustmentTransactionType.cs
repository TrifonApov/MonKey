using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonKey.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAdjustmentTransactionType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Transaction_Adjustment",
                table: "Transactions",
                sql: "[TransactionType] <> 'Adjustment' OR [CategoryId] IS NULL");

            // Existing accounts: the opening balance was only part of Accounts.Balance.
            // Record it as an "Opening balance" adjustment so Balance = SUM(Amount) holds
            // for old data too. Balances themselves are not changed.
            // Dated one second before the account's first transaction so it sorts first;
            // accounts without transactions get the migration time.
            migrationBuilder.Sql(@"
INSERT INTO [Transactions]
    ([Id], [TransactionType], [Amount], [Description], [DateCreated], [DateModified],
     [AccountId], [CategoryId], [TransferId], [ExchangeRate])
SELECT
    NEWID(),
    'Adjustment',
    a.[Balance] - ISNULL(t.[Total], 0),
    'Opening balance',
    ISNULL(DATEADD(SECOND, -1, t.[FirstDate]), GETDATE()),
    GETDATE(),
    a.[Id], NULL, NULL, NULL
FROM [Accounts] AS a
LEFT JOIN (
    SELECT [AccountId], SUM([Amount]) AS [Total], MIN([DateCreated]) AS [FirstDate]
    FROM [Transactions]
    GROUP BY [AccountId]
) AS t ON t.[AccountId] = a.[Id]
WHERE a.[Balance] - ISNULL(t.[Total], 0) <> 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Removing the adjustment rows leaves balances unchanged, which matches how
            // the data looked before this migration (opening balance only in Accounts.Balance).
            migrationBuilder.Sql("DELETE FROM [Transactions] WHERE [TransactionType] = 'Adjustment';");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Transaction_Adjustment",
                table: "Transactions");
        }
    }
}
