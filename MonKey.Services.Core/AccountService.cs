namespace MonKey.Services.Core
{
    using AutoMapper;
    using Contracts;
    using Data.Models;
    using Data.Repository.Contracts;
    using GCommon.Exceptions;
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

        public async Task<AccountDto?> GetAccountDetailsById(Guid accountId)
        {
            Account? userAccount = await accountRepository
                .GetAccountDetailsById(accountId);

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

            bool result = await accountRepository.CreateAccountAsync(account);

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

        public async Task DeleteAccountAsync(Guid accountId)
        {
            Account? account = await accountRepository
                .GetAccountDetailsById(accountId);

            if (account == null)
            {
                throw new EntityNotFoundException();
            }

            bool result = await accountRepository
                .DeleteAccountAsync(accountId);

            if (!result)
            {
                throw new EntityPersistFailureException();
            }
        }

        public async Task UpdateAccountAsync(Guid accountId, CreateAccountDto accountDto)
        {
            Account? account = await accountRepository
                .GetAccountDetailsById(accountId);

            if (account == null)
            {
                throw new EntityNotFoundException();
            }

            account.Name = accountDto.Name;
            account.Balance = accountDto.Balance;
            account.Description = accountDto.Description;
            
            bool result = await accountRepository
                .UpdateAccountAsync(account);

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
