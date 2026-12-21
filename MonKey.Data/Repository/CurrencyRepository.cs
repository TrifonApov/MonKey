namespace MonKey.Data.Repository
{
    using Contracts;
    using Microsoft.EntityFrameworkCore;
    using Models;

    public class CurrencyRepository : BaseRepository, ICurrencyRepository
    {
        public CurrencyRepository(MonkeyDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<IReadOnlyList<(Currency Currency, bool IsInUse)>> GetAllWithUsageAsync()
        {
            var currencies = await DbContext.Currencies
                .AsNoTracking()
                .OrderBy(currency => currency.Name)
                .Select(currency => new
                {
                    Currency = currency,
                    IsInUse = DbContext.Accounts.Any(account => account.CurrencyId == currency.Id)
                })
                .ToListAsync();

            return currencies
                .Select(item => (item.Currency, item.IsInUse))
                .ToArray();
        }

        public async Task<Currency?> GetByIdAsync(Guid currencyId)
        {
            return await DbContext.Currencies
                .AsNoTracking()
                .FirstOrDefaultAsync(currency => currency.Id == currencyId);
        }

        public async Task<bool> CodeExistsAsync(string code)
        {
            return await DbContext.Currencies.AnyAsync(currency => currency.Code == code);
        }

        public async Task<bool> NameExistsAsync(string name, Guid? excludedCurrencyId = null)
        {
            return await DbContext.Currencies
                .AnyAsync(currency => currency.Name == name
                    && (excludedCurrencyId == null || currency.Id != excludedCurrencyId));
        }

        public async Task<bool> IsInUseAsync(Guid currencyId)
        {
            // Archived accounts count too: they can be restored.
            return await DbContext.Accounts.AnyAsync(account => account.CurrencyId == currencyId);
        }

        public async Task CreateAsync(Currency currency)
        {
            await DbContext.Currencies.AddAsync(currency);
            await DbContext.SaveChangesAsync();
        }

        public async Task<bool> RenameAsync(Guid currencyId, string name)
        {
            Currency? currency = await DbContext.Currencies
                .FirstOrDefaultAsync(currency => currency.Id == currencyId);

            if (currency == null)
            {
                return false;
            }

            currency.Name = name;

            // Saving with nothing changed is still a success.
            await DbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid currencyId)
        {
            Currency? currency = await DbContext.Currencies
                .FirstOrDefaultAsync(currency => currency.Id == currencyId);

            if (currency == null)
            {
                return false;
            }

            DbContext.Currencies.Remove(currency);
            await DbContext.SaveChangesAsync();
            return true;
        }
    }
}
