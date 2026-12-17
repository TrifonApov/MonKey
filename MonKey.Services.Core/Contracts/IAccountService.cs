namespace MonKey.Services.Core.Contracts
{
    using Data.Models;
    using Models.Currency;
    using MonKey.Services.Models.Account;

    public interface IAccountService
    {
        Task<IEnumerable<AccountDto>> GetAllUserAccountsOrderByNameAsync(Guid userId);

        Task<IEnumerable<AccountDto>> GetArchivedUserAccountsAsync(Guid userId);

        /// <summary>Number of transfers between this account and other accounts.</summary>
        Task<int> GetTransferCountAsync(Guid userId, Guid accountId);

        /// <summary>All transactions of this account (including adjustments and transfer legs).</summary>
        Task<int> GetTransactionCountAsync(Guid userId, Guid accountId);

        /// <summary>Hides the account from lists and pickers; history and transfers stay. Throws EntityNotFoundException.</summary>
        Task ArchiveUserAccountAsync(Guid userId, Guid accountId);

        /// <summary>Makes an archived account active again. Throws EntityNotFoundException.</summary>
        Task RestoreUserAccountAsync(Guid userId, Guid accountId);

        Task<IEnumerable<CurrencyDto>> GetAllCurrenciesAsync();

        Task<AccountDto?> GetUserAccountByIdAsync(Guid userId, Guid accountId);

        Task CreateAccountAsync(CreateAccountDto accountDto);

        Task UpdateUserAccountAsync(Guid userId, Guid accountId, UpdateAccountDto accountDto);

        Task<bool> AccountExistsAsync(Guid userId, Guid accountId);

        Task<bool> IsAccountNameTakenAsync(Guid userId, string name, Guid? excludedAccountId = null);

        Task<bool> IsAccountNameTakenByArchivedAsync(Guid userId, string name, Guid? excludedAccountId = null);

        Task<bool> CurrencyExistsAsync(Guid currencyId);

        /// <summary>
        /// Deletes the account and its own transactions permanently.
        /// Throws AccountHasTransfersException if it has transfers with other accounts,
        /// EntityNotFoundException if the user has no such account.
        /// </summary>
        Task DeleteUserAccountAsync(Guid userId, Guid accountId);

        /// <summary>
        /// Sets the balance to <paramref name="actualBalance"/> by recording an Adjustment transaction.
        /// Returns the difference applied; 0 means it already matched and nothing was saved.
        /// </summary>
        Task<decimal> AdjustBalanceAsync(Guid userId, Guid accountId, decimal actualBalance, string? note);
    }
}
