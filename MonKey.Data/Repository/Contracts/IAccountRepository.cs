namespace MonKey.Data.Repository.Contracts
{
    using Models;

    public interface IAccountRepository
    {
        Task<IEnumerable<Account>> GetAllUserAccountsOrderByNameAsync(Guid userId);

        Task<IEnumerable<Currency>> GetAllCurrenciesOrderByNameAsync();

        Task<Account?> GetAccountDetailsById(Guid accountId);

        Task<bool> UpdateAccountAsync(Account account);

        Task<bool> DeleteAccountAsync(Guid accountId);

        Task<bool> AccountExistsAsync(Guid userId, Guid accountId);

        Task<bool> CreateAccountAsync(Account account);
    }
}
