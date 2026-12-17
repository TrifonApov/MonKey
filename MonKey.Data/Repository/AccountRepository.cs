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

        public async Task<bool> UpdateAccountAsync(Account account)
        {
            Account accountToUpdate = new()
            {
                Id = account.Id,
                Name = account.Name,
                Balance = account.Balance,
                Description = account.Description,
                CurrencyId = account.CurrencyId,
                OwnerId = account.OwnerId,
                IsDeleted = account.IsDeleted
            };

            DbContext.Accounts.Update(accountToUpdate);
            bool updateResult = await SaveChangesAsync() == 1;

            return updateResult;
        }
            
        public async Task<bool> DeleteUserAccountAsync(Guid userId, Guid accountId)
        {
            Account? account = await DbContext.Accounts
                .Include(account => account.Transactions)
                .FirstOrDefaultAsync(account => account.Id == accountId && account.OwnerId == userId);

            if (account == null)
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

        public async Task<bool> AccountNameExistsAsync(Guid userId, string name, Guid? excludedAccountId = null)
        {
            // SQL Server's default collation compares case-insensitively, the same
            // way the unique (OwnerId, Name) index does, so "cash" matches "Cash".
            return await DbContext.Accounts
                .AnyAsync(a => a.OwnerId == userId
                               && a.Name == name
                               && (excludedAccountId == null || a.Id != excludedAccountId));
        }

        public async Task<bool> CurrencyExistsAsync(Guid currencyId)
        {
            return await DbContext.Currencies.AnyAsync(c => c.Id == currencyId);
        }

        public async Task<bool> CreateAccountAsync(Account account)
        {
            await DbContext.Accounts.AddAsync(account);
            
            bool result = await SaveChangesAsync() == 1;

            return result;
        }
    }
}
