namespace MonKey.Data.Repository.Contracts
{
    using Models;

    public interface ICurrencyRepository
    {
        Task<IReadOnlyList<(Currency Currency, bool IsInUse)>> GetAllWithUsageAsync();
        Task<Currency?> GetByIdAsync(Guid currencyId);
        Task<bool> CodeExistsAsync(string code);
        Task<bool> NameExistsAsync(string name, Guid? excludedCurrencyId = null);
        Task<bool> IsInUseAsync(Guid currencyId);
        Task CreateAsync(Currency currency);

        /// <summary>False when the currency doesn't exist.</summary>
        Task<bool> RenameAsync(Guid currencyId, string name);

        /// <summary>False when the currency doesn't exist.</summary>
        Task<bool> DeleteAsync(Guid currencyId);
    }
}
