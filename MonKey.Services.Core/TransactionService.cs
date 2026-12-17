namespace MonKey.Services.Core
{
    using AutoMapper;
    using Contracts;
    using Data.Models;
    using Data.Repository.Contracts;
    using Models.Transaction;

    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository transactionRepository;
        private readonly IMapper mapper;

        public TransactionService(ITransactionRepository transactionRepository, IMapper mapper)
        {
            this.transactionRepository = transactionRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<TransactionDto>> GetUserTransactionsAsync(Guid userId, DateTime from, DateTime to, Guid? accountId = null)
        {
            IEnumerable<Transaction> transactions = await transactionRepository
                .GetUserTransactionsAsync(userId, from, to, accountId);

            IEnumerable<TransactionDto> userTransactionsAsync = mapper
                .Map<IEnumerable<TransactionDto>>(transactions);

            return userTransactionsAsync;
        }

        public async Task<TransactionDto?> GetUserTransactionAsync(Guid userId, Guid transactionId)
        {
            Transaction? transaction = await transactionRepository
                .GetUserTransactionAsync(userId, transactionId);

            TransactionDto? userTransactionAsync = transaction == null ? null : mapper.Map<TransactionDto>(transaction);

            return userTransactionAsync;
        }

        public async Task<IEnumerable<TransactionAccountDto>> GetUserAccountsAsync(Guid userId)
        {
            IEnumerable<Account> accounts = await transactionRepository
                .GetUserAccountsAsync(userId);

            IEnumerable<TransactionAccountDto> transactionAccountDtos = accounts
                .Select(account => new TransactionAccountDto
                {
                    Id = account.Id,
                    Name = account.Name,
                    Balance = account.Balance,
                    CurrencyCode = account.Currency.Code
                }).ToArray();

            return transactionAccountDtos;
        }

        public async Task<IEnumerable<TransactionCategoryDto>> GetUserCategoriesAsync(Guid userId)
        {
            IEnumerable<Category> categories = await transactionRepository.GetUserCategoriesAsync(userId);
            IDictionary<Guid, int> transactionCounts = await transactionRepository.GetCategoryTransactionCountsAsync(userId);

            return categories
                .Select(category => new TransactionCategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    CategoryType = category.CategoryType.ToString(),
                    IconUrl = category.Icon.Url,
                    TransactionsCount = transactionCounts.TryGetValue(category.Id, out int count) ? count : 0
                })
                .OrderByDescending(category => category.TransactionsCount)
                .ThenBy(category => category.Name)
                .ToArray();
        }

        public async Task<bool> CreateTransactionAsync(Guid userId, CreateTransactionDto transactionDto)
        {
            Transaction transaction = new()
            {
                Id = Guid.NewGuid(),
                TransactionType = transactionDto.TransactionType,
                Amount = transactionDto.Amount,
                Description = transactionDto.Description,
                DateCreated = transactionDto.DateCreated,
                DateModified = DateTime.Now,
                AccountId = transactionDto.AccountId,
                CategoryId = transactionDto.CategoryId
            };

            bool transactionAsync = await transactionRepository
                .CreateTransactionAsync(userId, transaction);

            return transactionAsync;
        }

        public async Task<bool> UpdateTransactionAsync(Guid userId, Guid transactionId, CreateTransactionDto transactionDto)
        {
            Transaction transaction = new()
            {
                TransactionType = transactionDto.TransactionType,
                Amount = transactionDto.Amount,
                Description = transactionDto.Description,
                DateCreated = transactionDto.DateCreated,
                DateModified = DateTime.Now,
                AccountId = transactionDto.AccountId,
                CategoryId = transactionDto.CategoryId
            };

            return await transactionRepository.UpdateTransactionAsync(userId, transactionId, transaction);
        }

        public async Task<bool> DeleteTransactionAsync(Guid userId, Guid transactionId)
        {
            bool deleteTransactionAsync = await transactionRepository
                .DeleteTransactionAsync(userId, transactionId);

            return deleteTransactionAsync;
        }

        public async Task<TransferTransactionDto?> GetUserTransferAsync(Guid userId, Guid transferId)
        {
            IEnumerable<Transaction> transferTransactions = await transactionRepository.GetUserTransferAsync(userId, transferId);
            Transaction? source = transferTransactions.FirstOrDefault(transaction => transaction.Amount < 0);
            Transaction? destination = transferTransactions.FirstOrDefault(transaction => transaction.Amount > 0);

            if (source == null || destination == null)
            {
                return null;
            }

            return new TransferTransactionDto
            {
                TransferId = transferId,
                SourceAccountId = source.AccountId,
                SourceAccountName = source.Account.Name,
                SourceCurrencyCode = source.Account.Currency.Code,
                DestinationAccountId = destination.AccountId,
                DestinationAccountName = destination.Account.Name,
                DestinationCurrencyCode = destination.Account.Currency.Code,
                Amount = Math.Abs(source.Amount),
                ExchangeRate = source.ExchangeRate ?? 1m,
                DateCreated = source.DateCreated,
                Description = source.Description
            };
        }

        public async Task<bool> CreateTransferAsync(Guid userId, CreateTransferDto transferDto)
        {
            Guid transferId = Guid.NewGuid();
            (Transaction source, Transaction destination) = CreateTransferLegs(transferId, transferDto);
            return await transactionRepository.CreateTransferAsync(userId, source, destination);
        }

        public async Task<bool> UpdateTransferAsync(Guid userId, Guid transferId, CreateTransferDto transferDto)
        {
            (Transaction source, Transaction destination) = CreateTransferLegs(transferId, transferDto);
            return await transactionRepository.UpdateTransferAsync(userId, transferId, source, destination);
        }

        public async Task<bool> DeleteTransferAsync(Guid userId, Guid transferId)
        {
            return await transactionRepository.DeleteTransferAsync(userId, transferId);
        }

        private static (Transaction Source, Transaction Destination) CreateTransferLegs(Guid transferId, CreateTransferDto transferDto)
        {
            decimal amount = Math.Abs(transferDto.Amount);
            decimal destinationAmount = Math.Round(amount * transferDto.ExchangeRate, 2, MidpointRounding.AwayFromZero);
            DateTime now = DateTime.Now;

            Transaction source = new()
            {
                Id = Guid.NewGuid(),
                TransactionType = TransactionType.Transfer,
                Amount = -amount,
                Description = transferDto.Description,
                DateCreated = transferDto.DateCreated,
                DateModified = now,
                AccountId = transferDto.SourceAccountId,
                TransferId = transferId,
                ExchangeRate = transferDto.ExchangeRate
            };
            Transaction destination = new()
            {
                Id = Guid.NewGuid(),
                TransactionType = TransactionType.Transfer,
                Amount = destinationAmount,
                Description = transferDto.Description,
                DateCreated = transferDto.DateCreated,
                DateModified = now,
                AccountId = transferDto.DestinationAccountId,
                TransferId = transferId
            };

            return (source, destination);
        }
    }
}
