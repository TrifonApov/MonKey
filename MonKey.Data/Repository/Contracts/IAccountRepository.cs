namespace MonKey.Data.Repository.Contracts
{
    using Models;

    public interface IAccountRepository
    {
        Task<IEnumerable<Account>> GetAllUserAccountsOrderByNameAsync(Guid userId);

        Task<IEnumerable<Currency>> GetAllCurrenciesOrderByNameAsync();

        Task<Account?> GetUserAccountByIdAsync(Guid userId, Guid accountId);

        Task<bool> UpdateAccountDetailsAsync(Guid userId, Guid accountId, string name, string? description);

        Task<bool> DeleteUserAccountAsync(Guid userId, Guid accountId);

        Task<bool> AccountExistsAsync(Guid userId, Guid accountId);

        Task<bool> AccountNameExistsAsync(Guid userId, string name, Guid? excludedAccountId = null);

        Task<bool> CurrencyExistsAsync(Guid currencyId);

        Task<bool> CreateAccountAsync(Account account);
    }
}
