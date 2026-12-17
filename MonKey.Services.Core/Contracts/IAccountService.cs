namespace MonKey.Services.Core.Contracts
{
    using Data.Models;
    using Models.Currency;
    using MonKey.Services.Models.Account;

    public interface IAccountService
    {
        Task<IEnumerable<AccountDto>> GetAllUserAccountsOrderByNameAsync(Guid userId);

        Task<IEnumerable<CurrencyDto>> GetAllCurrenciesAsync();

        Task<AccountDto?> GetUserAccountByIdAsync(Guid userId, Guid accountId);

        Task CreateAccountAsync(CreateAccountDto accountDto);

        Task UpdateUserAccountAsync(Guid userId, Guid accountId, UpdateAccountDto accountDto);

        Task<bool> AccountExistsAsync(Guid userId, Guid accountId);

        Task<bool> IsAccountNameTakenAsync(Guid userId, string name, Guid? excludedAccountId = null);

        Task<bool> CurrencyExistsAsync(Guid currencyId);

        Task DeleteUserAccountAsync(Guid userId, Guid accountId);
    }
}
