namespace MonKey.Data.Repository.Contracts
{
    using Models;

    public interface IAccountRepository
    {
        Task<IEnumerable<Account>> GetAllUserAccountsOrderByNameAsync(Guid userId);

        Task<IEnumerable<Currency>> GetAllCurrenciesOrderByNameAsync();

        Task<Account?> GetUserAccountByIdAsync(Guid userId, Guid accountId);

        Task<bool> UpdateAccountAsync(Account account);

        Task<bool> DeleteUserAccountAsync(Guid userId, Guid accountId);

        Task<bool> AccountExistsAsync(Guid userId, Guid accountId);

        Task<bool> CreateAccountAsync(Account account);
    }
}
