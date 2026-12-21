namespace MonKey.Data.Repository
{
    using Contracts;
    using Microsoft.EntityFrameworkCore;
    using Models;

    public class AccountRepository : BaseRepository, IAccountRepository
    {
        public AccountRepository(MonkeyDbContext dbContext) 
            : base(dbContext)
        {
        }

        public async Task<IEnumerable<Account>> GetAllUserAccountsOrderByNameAsync(Guid userId)
        {
            IQueryable<Account> userAccounts = DbContext
                .Accounts
                .Where(a => a.OwnerId == userId && !a.IsDeleted)
                .Include(a=>a.Currency)
                .AsNoTracking()
                .OrderBy(a => a.Name);

            return await userAccounts.ToArrayAsync();
        }

        public async Task<IEnumerable<Account>> GetArchivedUserAccountsOrderByNameAsync(Guid userId)
        {
            return await DbContext.Accounts
                .Where(a => a.OwnerId == userId && a.IsDeleted)
                .Include(a => a.Currency)
                .AsNoTracking()
                .OrderBy(a => a.Name)
                .ToArrayAsync();
        }

        public Task<bool> SetArchivedAsync(Guid userId, Guid accountId, bool archived)
        {
            return RetryOnConflictAsync(() => TrySetArchivedAsync(userId, accountId, archived));
        }

        private async Task<bool> TrySetArchivedAsync(Guid userId, Guid accountId, bool archived)
        {
            Account? account = await DbContext.Accounts
                .FirstOrDefaultAsync(a => a.Id == accountId && a.OwnerId == userId);

            if (account == null)
            {
                return false;
            }

            // IsDeleted is the "archived" flag (kept under its original column name).
            account.IsDeleted = archived;
            await SaveChangesAsync();

            return true;
        }

        public async Task<int> CountTransfersAsync(Guid userId, Guid accountId)
        {
            return await DbContext.Transactions
                .CountAsync(t => t.AccountId == accountId
                                 && t.Account.OwnerId == userId
                                 && t.TransferId != null);
        }

        public async Task<int> CountTransactionsAsync(Guid userId, Guid accountId)
        {
            return await DbContext.Transactions
                .CountAsync(t => t.AccountId == accountId && t.Account.OwnerId == userId);
        }

        public async Task<IEnumerable<Currency>> GetAllCurrenciesOrderByNameAsync()
        {
            return await DbContext.Currencies
                .AsNoTracking()
                .OrderBy(currency => currency.Name)
                .ToArrayAsync();
        }

        public async Task<Account?> GetUserAccountByIdAsync(Guid userId, Guid accountId)
        {
            return await DbContext.Accounts
                .AsNoTracking()
                .Include(a => a.Currency)
                .FirstOrDefaultAsync(a => a.Id == accountId && a.OwnerId == userId);
        }

        public Task<bool> UpdateAccountDetailsAsync(Guid userId, Guid accountId, string name, string? description)
        {
            return RetryOnConflictAsync(() => TryUpdateAccountDetailsAsync(userId, accountId, name, description));
        }

        private async Task<bool> TryUpdateAccountDetailsAsync(Guid userId, Guid accountId, string name, string? description)
        {
            // Archived accounts are read-only until restored.
            Account? account = await DbContext.Accounts
                .FirstOrDefaultAsync(a => a.Id == accountId && a.OwnerId == userId && !a.IsDeleted);

            if (account == null)
            {
                return false;
            }

            // Tracked entity: EF writes only the columns that changed (Name, Description).
            // Balance is never part of this UPDATE, so a transaction saved in the
            // meantime can't be overwritten by an account edit.
            account.Name = name;
            account.Description = description;

            await SaveChangesAsync();

            return true;
        }
            
        public Task<bool> DeleteUserAccountAsync(Guid userId, Guid accountId)
        {
            return RetryOnConflictAsync(() => TryDeleteUserAccountAsync(userId, accountId));
        }

        private async Task<bool> TryDeleteUserAccountAsync(Guid userId, Guid accountId)
        {
            Account? account = await DbContext.Accounts
                .Include(account => account.Transactions)
                .FirstOrDefaultAsync(account => account.Id == accountId && account.OwnerId == userId);

            // Checked here, on the data being deleted: a transfer may have been added a moment ago.
            if (account == null || account.Transactions.Any(transaction => transaction.TransferId != null))
            {
                return false;
            }

            DbContext.Transactions.RemoveRange(account.Transactions);
            DbContext.Accounts.Remove(account);

            return await SaveChangesAsync() > 0;
        }

        public async Task<bool> AccountExistsAsync(Guid userId, Guid accountId)
        {
            return await DbContext.Accounts.AnyAsync(a => a.Id == accountId && a.OwnerId == userId);
        }

        public async Task<bool> AccountNameExistsAsync(Guid userId, string name, Guid? excludedAccountId = null, bool? archived = null)
        {
            // SQL Server's default collation compares case-insensitively, the same
            // way the unique (OwnerId, Name) index does, so "cash" matches "Cash".
            // The index covers archived accounts too, so they are included by default.
            return await DbContext.Accounts
                .AnyAsync(a => a.OwnerId == userId
                               && a.Name == name
                               && (excludedAccountId == null || a.Id != excludedAccountId)
                               && (archived == null || a.IsDeleted == archived));
        }

        public async Task<bool> CurrencyExistsAsync(Guid currencyId)
        {
            return await DbContext.Currencies.AnyAsync(c => c.Id == currencyId);
        }

        public Task<decimal?> AdjustBalanceAsync(Guid userId, Guid accountId, decimal actualBalance, string description, DateTime date)
        {
            return RetryOnConflictAsync(() => TryAdjustBalanceAsync(userId, accountId, actualBalance, description, date));
        }

        private async Task<decimal?> TryAdjustBalanceAsync(Guid userId, Guid accountId, decimal actualBalance, string description, DateTime date)
        {
            Account? account = await DbContext.Accounts
                .FirstOrDefaultAsync(a => a.Id == accountId && a.OwnerId == userId && !a.IsDeleted);

            if (account == null)
            {
                return null;
            }

            // The difference is worked out from the balance as it is now in the
            // database, not from what the form showed when it was opened.
            decimal difference = actualBalance - account.Balance;

            if (difference == 0)
            {
                return 0;
            }

            account.Balance += difference;
            await DbContext.Transactions.AddAsync(new Transaction
            {
                Id = Guid.NewGuid(),
                TransactionType = TransactionType.Adjustment,
                Amount = difference,
                Description = description,
                DateCreated = date,
                DateModified = date,
                AccountId = account.Id
            });

            await SaveChangesAsync();

            return difference;
        }

        public async Task<bool> CreateAccountAsync(Account account)
        {
            await DbContext.Accounts.AddAsync(account);

            // The account may come with its opening-balance transaction, so more than one row.
            bool result = await SaveChangesAsync() > 0;

            return result;
        }
    }
}
