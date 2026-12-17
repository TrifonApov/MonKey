namespace MonKey.Services.Core
{
    using AutoMapper;
    using Contracts;
    using Data.Models;
    using Data.Repository.Contracts;
    using GCommon.Exceptions;
    using Microsoft.EntityFrameworkCore;
    using Models.Account;
    using Models.Currency;

    public class AccountService : IAccountService
    {
        private readonly IAccountRepository accountRepository;
        private readonly IMapper mapper;

        public AccountService(IAccountRepository accountRepository, IMapper mapper)
        {
            this.accountRepository = accountRepository;
            this.mapper = mapper;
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

            bool result;
            try
            {
                result = await accountRepository.CreateAccountAsync(account);
            }
            catch (DbUpdateException ex)
            {
                // e.g. the unique (OwnerId, Name) index when two requests race past the name check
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

        public async Task<bool> CurrencyExistsAsync(Guid currencyId)
        {
            return await accountRepository
                .CurrencyExistsAsync(currencyId);
        }

        public async Task DeleteUserAccountAsync(Guid userId, Guid accountId)
        {
            // The repository looks the account up by owner, so "false" means
            // there is no such account for this user. A failed save throws.
            bool deleted = await accountRepository
                .DeleteUserAccountAsync(userId, accountId);

            if (!deleted)
            {
                throw new EntityNotFoundException();
            }
        }

        public async Task UpdateUserAccountAsync(Guid userId, Guid accountId, CreateAccountDto accountDto)
        {
            Account? account = await accountRepository
                .GetUserAccountByIdAsync(userId, accountId);

            if (account == null)
            {
                throw new EntityNotFoundException();
            }

            account.Name = accountDto.Name;
            account.Balance = accountDto.Balance;
            account.Description = accountDto.Description;

            bool result;
            try
            {
                result = await accountRepository
                    .UpdateAccountAsync(account);
            }
            catch (DbUpdateException ex)
            {
                throw new EntityPersistFailureException(ex.Message, ex);
            }

            if (!result)
            {
                throw new EntityPersistFailureException();
            }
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
