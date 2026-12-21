namespace MonKey.Services.Core
{
    using AutoMapper;
    using Contracts;
    using Data.Models;
    using Data.Repository.Contracts;
    using GCommon.Exceptions;
    using Microsoft.EntityFrameworkCore;
    using Common;
    using Microsoft.Extensions.Logging;
    using Models.Account;
    using Models.Currency;
    using static GCommon.OutputMessages.Account;

    public class AccountService : IAccountService
    {
        private readonly IAccountRepository accountRepository;
        private readonly IMapper mapper;
        private readonly ILogger<AccountService> logger;
        private readonly IUserClock userClock;

        public AccountService(
            IAccountRepository accountRepository,
            IMapper mapper,
            ILogger<AccountService> logger,
            IUserClock userClock)
        {
            this.accountRepository = accountRepository;
            this.mapper = mapper;
            this.logger = logger;
            this.userClock = userClock;
        }

        public async Task<IEnumerable<AccountDto>> GetAllUserAccountsOrderByNameAsync(Guid userId)
        {
            IEnumerable<Account> userAccounts = await accountRepository
                .GetAllUserAccountsOrderByNameAsync(userId);


            IEnumerable<AccountDto> allAccountDtos = mapper
                .Map<IEnumerable<AccountDto>>(userAccounts)
                .OrderBy(a => a.Name)
                .ToArray();

            return allAccountDtos;
        }

        public async Task<IEnumerable<AccountDto>> GetArchivedUserAccountsAsync(Guid userId)
        {
            IEnumerable<Account> archivedAccounts = await accountRepository
                .GetArchivedUserAccountsOrderByNameAsync(userId);

            return mapper.Map<IEnumerable<AccountDto>>(archivedAccounts).ToArray();
        }

        public async Task<int> GetTransferCountAsync(Guid userId, Guid accountId)
        {
            return await accountRepository.CountTransfersAsync(userId, accountId);
        }

        public async Task<int> GetTransactionCountAsync(Guid userId, Guid accountId)
        {
            return await accountRepository.CountTransactionsAsync(userId, accountId);
        }

        public async Task ArchiveUserAccountAsync(Guid userId, Guid accountId)
        {
            await SetArchivedAsync(userId, accountId, archived: true);
        }

        public async Task RestoreUserAccountAsync(Guid userId, Guid accountId)
        {
            await SetArchivedAsync(userId, accountId, archived: false);
        }

        public async Task<AccountDto?> GetUserAccountByIdAsync(Guid userId, Guid accountId)
        {
            Account? userAccount = await accountRepository
                .GetUserAccountByIdAsync(userId, accountId);

            if (userAccount == null)
            {
                return null;
            }

            AccountDto accountDtos = mapper
                .Map<AccountDto>(userAccount);

            return accountDtos;
        }

        public async Task CreateAccountAsync(CreateAccountDto accountDto)
        {
            Account account = mapper.Map<Account>(accountDto);

            // Balance = SUM(transactions): the starting amount is recorded as a
            // transaction, so it shows in the history and can be corrected later.
            if (account.Balance != 0)
            {
                DateTime now = userClock.Now;
                account.Transactions.Add(new Transaction
                {
                    Id = Guid.NewGuid(),
                    TransactionType = TransactionType.Adjustment,
                    Amount = account.Balance,
                    Description = OpeningBalanceDescription,
                    DateCreated = now,
                    DateModified = now
                });
            }

            bool result;
            try
            {
                result = await accountRepository.CreateAccountAsync(account);
            }
            catch (DbUpdateException ex)
            {
                // e.g. the unique (OwnerId, Name) index when two requests race past the name check
                logger.LogError(ex, "Could not create an account for user {UserId}.", account.OwnerId);
                throw new EntityPersistFailureException(ex.Message, ex);
            }

            if (!result)
            {
                throw new EntityPersistFailureException();
            }
        }

        public async Task<bool> AccountExistsAsync(Guid userId, Guid accountId)
        {
            bool accountExistsAsync = await accountRepository
                .AccountExistsAsync(userId, accountId);

            return accountExistsAsync;
        }

        public async Task<bool> IsAccountNameTakenAsync(Guid userId, string name, Guid? excludedAccountId = null)
        {
            return await accountRepository
                .AccountNameExistsAsync(userId, name, excludedAccountId);
        }

        public async Task<bool> IsAccountNameTakenByArchivedAsync(Guid userId, string name, Guid? excludedAccountId = null)
        {
            return await accountRepository
                .AccountNameExistsAsync(userId, name, excludedAccountId, archived: true);
        }

        public async Task<bool> CurrencyExistsAsync(Guid currencyId)
        {
            return await accountRepository
                .CurrencyExistsAsync(currencyId);
        }

        public async Task DeleteUserAccountAsync(Guid userId, Guid accountId)
        {
            // Deleting a transfer leg would leave the other account's side behind
            // (or require changing that account), so permanent delete is only for
            // accounts without transfers. Archive is the alternative.
            // The repository checks this together with the delete and returns "false" if the
            // account has transfers or doesn't exist for this user. A failed save throws.
            bool deleted = await accountRepository
                .DeleteUserAccountAsync(userId, accountId);

            if (!deleted)
            {
                int transferCount = await accountRepository
                    .CountTransfersAsync(userId, accountId);

                throw transferCount > 0
                    ? new AccountHasTransfersException(transferCount)
                    : new EntityNotFoundException();
            }
        }

        private async Task SetArchivedAsync(Guid userId, Guid accountId, bool archived)
        {
            bool found;
            try
            {
                found = await accountRepository
                    .SetArchivedAsync(userId, accountId, archived);
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(ex, "Could not set archived = {Archived} on account {AccountId} for user {UserId}.",
                    archived, accountId, userId);
                throw new EntityPersistFailureException(ex.Message, ex);
            }

            if (!found)
            {
                throw new EntityNotFoundException();
            }
        }

        public async Task UpdateUserAccountAsync(Guid userId, Guid accountId, UpdateAccountDto accountDto)
        {
            bool found;
            try
            {
                found = await accountRepository
                    .UpdateAccountDetailsAsync(userId, accountId, accountDto.Name, accountDto.Description);
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(ex, "Could not update account {AccountId} for user {UserId}.", accountId, userId);
                throw new EntityPersistFailureException(ex.Message, ex);
            }

            if (!found)
            {
                throw new EntityNotFoundException();
            }
        }

        public async Task<decimal> AdjustBalanceAsync(Guid userId, Guid accountId, decimal actualBalance, string? note)
        {
            string description = string.IsNullOrWhiteSpace(note)
                ? BalanceAdjustmentDescription
                : note.Trim();

            // Money columns are decimal(14,2); round here so the balance and the
            // adjustment amount are rounded the same way.
            actualBalance = Math.Round(actualBalance, 2, MidpointRounding.AwayFromZero);

            decimal? difference;
            try
            {
                difference = await accountRepository
                    .AdjustBalanceAsync(userId, accountId, actualBalance, description, userClock.Now);
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(ex, "Could not adjust the balance of account {AccountId} for user {UserId}.", accountId, userId);
                throw new EntityPersistFailureException(ex.Message, ex);
            }

            if (difference == null)
            {
                throw new EntityNotFoundException();
            }

            return difference.Value;
        }

        public async Task<IEnumerable<CurrencyDto>> GetAllCurrenciesAsync()
        {
            IEnumerable<Currency> allCurrencies = await accountRepository
                .GetAllCurrenciesOrderByNameAsync();

            IEnumerable<CurrencyDto> currencyDtos = mapper
                .Map<IEnumerable<CurrencyDto>>(allCurrencies);

            return currencyDtos;
        }
    }
}
