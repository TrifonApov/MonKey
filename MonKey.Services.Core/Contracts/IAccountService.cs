namespace MonKey.Services.Core.Contracts
{
    using Data.Models;
    using Models.Currency;
    using MonKey.Services.Models.Account;

    public interface IAccountService
    {
        Task<IEnumerable<AccountDto>> GetAllUserAccountsOrderByNameAsync(Guid userId);

        Task<IEnumerable<CurrencyDto>> GetAllCurrenciesAsync();

        Task<AccountDto?> GetAccountDetailsById(Guid accountId);

        Task CreateAccountAsync(CreateAccountDto accountDto);

        Task UpdateAccountAsync(Guid accountId, CreateAccountDto accountDto);

        Task<bool> AccountExistsAsync(Guid userId, Guid accountId);

        Task DeleteAccountAsync(Guid accountId);
    }
}
