namespace MonKey.Data.Repository
{
    using Contracts;
    using Microsoft.EntityFrameworkCore;
    using Models;

    public class TransactionRepository : BaseRepository, ITransactionRepository
    {
        public TransactionRepository(MonkeyDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<IEnumerable<Transaction>> GetUserTransactionsAsync(Guid userId, DateTime from, DateTime to, Guid? accountId = null)
        {
            return await DbContext.Transactions
                .Where(transaction => transaction.Account.OwnerId == userId
                    && transaction.DateCreated >= from
                    && transaction.DateCreated < to
                    // Account filter: the account's own transactions, plus the other leg of
                    // its transfers, so a transfer still shows both accounts ("from X to Y").
                    && (accountId == null
                        || transaction.AccountId == accountId
                        || (transaction.TransferId != null
                            && DbContext.Transactions.Any(other => other.TransferId == transaction.TransferId
                                                                   && other.AccountId == accountId))))
                .Include(transaction => transaction.Account)
                    .ThenInclude(account => account.Currency)
                .Include(transaction => transaction.Category)
                    .ThenInclude(category => category!.Icon)
                .AsNoTracking()
                .OrderByDescending(transaction => transaction.DateCreated)
                .ToArrayAsync();
        }

        public async Task<Transaction?> GetUserTransactionAsync(Guid userId, Guid transactionId)
        {
            return await DbContext.Transactions
                .Where(transaction => transaction.Id == transactionId && transaction.Account.OwnerId == userId)
                .Include(transaction => transaction.Account)
                    .ThenInclude(account => account.Currency)
                .Include(transaction => transaction.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Account>> GetUserAccountsAsync(Guid userId)
        {
            return await DbContext.Accounts
                .Where(account => account.OwnerId == userId && !account.IsDeleted)
                .Include(account => account.Currency)
                .AsNoTracking()
                .OrderBy(account => account.Name)
                .ToArrayAsync();
        }

        public async Task<IEnumerable<Category>> GetUserCategoriesAsync(Guid userId)
        {
            return await DbContext.Categories
                .Where(category => category.OwnerId == userId)
                .Include(category => category.Icon)
                .AsNoTracking()
                .OrderBy(category => category.Name)
                .ToArrayAsync();
        }

        public async Task<IDictionary<Guid, int>> GetCategoryTransactionCountsAsync(Guid userId)
        {
            return await DbContext.Transactions
                .Where(transaction => transaction.CategoryId.HasValue
                    && transaction.Category!.OwnerId == userId)
                .GroupBy(transaction => transaction.CategoryId!.Value)
                .Select(group => new { CategoryId = group.Key, Count = group.Count() })
                .ToDictionaryAsync(group => group.CategoryId, group => group.Count);
        }

        public Task<bool> CreateTransactionAsync(Guid userId, Transaction transaction)
        {
            return RetryOnConflictAsync(() => TryCreateTransactionAsync(userId, transaction));
        }

        private async Task<bool> TryCreateTransactionAsync(Guid userId, Transaction transaction)
        {
            Account? account = await DbContext.Accounts
                .FirstOrDefaultAsync(account => account.Id == transaction.AccountId
                    && account.OwnerId == userId
                    && !account.IsDeleted);

            bool categoryExists = await UserCategoryMatchesAsync(userId, transaction.CategoryId, transaction.TransactionType);

            if (account == null || !categoryExists)
            {
                return false;
            }

            account.Balance += transaction.Amount;
            transaction.Account = account; // on a retry it still points to the outdated account
            await DbContext.Transactions.AddAsync(transaction);

            return await SaveChangesAsync() > 0;
        }

        public Task<bool> UpdateTransactionAsync(Guid userId, Guid transactionId, Transaction transaction)
        {
            return RetryOnConflictAsync(() => TryUpdateTransactionAsync(userId, transactionId, transaction));
        }

        private async Task<bool> TryUpdateTransactionAsync(Guid userId, Guid transactionId, Transaction transaction)
        {
            Transaction? existingTransaction = await DbContext.Transactions
                .Include(current => current.Account)
                .FirstOrDefaultAsync(current => current.Id == transactionId
                    && current.Account.OwnerId == userId);

            // Transfers have their own edit flow; adjustments are changed by adding a new
            // adjustment (or deleting this one), never by turning them into income/expense.
            if (existingTransaction == null
                || existingTransaction.TransactionType is TransactionType.Transfer or TransactionType.Adjustment
                || existingTransaction.Account.IsDeleted) // archived accounts are read-only
            {
                return false;
            }

            Account? targetAccount = existingTransaction.AccountId == transaction.AccountId
                ? existingTransaction.Account
                : await DbContext.Accounts.FirstOrDefaultAsync(account => account.Id == transaction.AccountId
                    && account.OwnerId == userId
                    && !account.IsDeleted);
            bool categoryExists = await UserCategoryMatchesAsync(userId, transaction.CategoryId, transaction.TransactionType);

            if (targetAccount == null || !categoryExists)
            {
                return false;
            }

            existingTransaction.Account.Balance -= existingTransaction.Amount;
            targetAccount.Balance += transaction.Amount;
            existingTransaction.TransactionType = transaction.TransactionType;
            existingTransaction.Amount = transaction.Amount;
            existingTransaction.Description = transaction.Description;
            existingTransaction.DateCreated = transaction.DateCreated;
            existingTransaction.DateModified = transaction.DateModified;
            existingTransaction.Account = targetAccount;
            existingTransaction.AccountId = transaction.AccountId;
            existingTransaction.CategoryId = transaction.CategoryId;

            return await SaveChangesAsync() > 0;
        }

        public Task<bool> DeleteTransactionAsync(Guid userId, Guid transactionId)
        {
            return RetryOnConflictAsync(() => TryDeleteTransactionAsync(userId, transactionId));
        }

        private async Task<bool> TryDeleteTransactionAsync(Guid userId, Guid transactionId)
        {
            Transaction? transaction = await DbContext.Transactions
                .Include(current => current.Account)
                .FirstOrDefaultAsync(current => current.Id == transactionId
                    && current.Account.OwnerId == userId);

            // Archived accounts are read-only: their balance and history must not change.
            if (transaction == null || transaction.Account.IsDeleted)
            {
                return false;
            }

            if (transaction.TransferId.HasValue)
            {
                return await TryDeleteTransferAsync(userId, transaction.TransferId.Value);
            }

            transaction.Account.Balance -= transaction.Amount;
            DbContext.Transactions.Remove(transaction);

            return await SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Transaction>> GetUserTransferAsync(Guid userId, Guid transferId)
        {
            return await DbContext.Transactions
                .Where(transaction => transaction.TransferId == transferId && transaction.Account.OwnerId == userId)
                .Include(transaction => transaction.Account)
                    .ThenInclude(account => account.Currency)
                .AsNoTracking()
                .ToArrayAsync();
        }

        public Task<bool> CreateTransferAsync(Guid userId, Transaction sourceTransaction, Transaction destinationTransaction)
        {
            return RetryOnConflictAsync(() => TryCreateTransferAsync(userId, sourceTransaction, destinationTransaction));
        }

        private async Task<bool> TryCreateTransferAsync(Guid userId, Transaction sourceTransaction, Transaction destinationTransaction)
        {
            if (sourceTransaction.AccountId == destinationTransaction.AccountId)
            {
                return false;
            }

            Guid[] accountIds = [sourceTransaction.AccountId, destinationTransaction.AccountId];
            List<Account> accounts = await DbContext.Accounts
                .Where(account => accountIds.Contains(account.Id)
                    && account.OwnerId == userId
                    && !account.IsDeleted)
                .ToListAsync();

            if (accounts.Count != 2)
            {
                return false;
            }

            // Set the accounts explicitly: on a retry the legs still point to the outdated ones.
            sourceTransaction.Account = accounts.Single(account => account.Id == sourceTransaction.AccountId);
            destinationTransaction.Account = accounts.Single(account => account.Id == destinationTransaction.AccountId);
            sourceTransaction.Account.Balance += sourceTransaction.Amount;
            destinationTransaction.Account.Balance += destinationTransaction.Amount;
            await DbContext.Transactions.AddRangeAsync(sourceTransaction, destinationTransaction);

            return await SaveChangesAsync() > 0;
        }

        public Task<bool> UpdateTransferAsync(Guid userId, Guid transferId, Transaction sourceTransaction, Transaction destinationTransaction)
        {
            return RetryOnConflictAsync(() => TryUpdateTransferAsync(userId, transferId, sourceTransaction, destinationTransaction));
        }

        private async Task<bool> TryUpdateTransferAsync(Guid userId, Guid transferId, Transaction sourceTransaction, Transaction destinationTransaction)
        {
            List<Transaction> existingTransactions = await DbContext.Transactions
                .Include(transaction => transaction.Account)
                .Where(transaction => transaction.TransferId == transferId
                    && transaction.Account.OwnerId == userId)
                .ToListAsync();
            if (existingTransactions.Count != 2
                || sourceTransaction.AccountId == destinationTransaction.AccountId
                || existingTransactions.Any(transaction => transaction.Account.IsDeleted)) // archived accounts are read-only
            {
                return false;
            }

            Guid[] accountIds = [sourceTransaction.AccountId, destinationTransaction.AccountId];
            List<Account> targetAccounts = await DbContext.Accounts
                .Where(account => accountIds.Contains(account.Id)
                    && account.OwnerId == userId
                    && !account.IsDeleted)
                .ToListAsync();
            if (targetAccounts.Count != 2)
            {
                return false;
            }

            foreach (Transaction existingTransaction in existingTransactions)
            {
                existingTransaction.Account.Balance -= existingTransaction.Amount;
            }

            Account sourceAccount = targetAccounts.Single(account => account.Id == sourceTransaction.AccountId);
            Account destinationAccount = targetAccounts.Single(account => account.Id == destinationTransaction.AccountId);
            sourceAccount.Balance += sourceTransaction.Amount;
            destinationAccount.Balance += destinationTransaction.Amount;

            Transaction source = existingTransactions.Single(transaction => transaction.Amount < 0);
            Transaction destination = existingTransactions.Single(transaction => transaction.Amount > 0);
            UpdateTransferLeg(source, sourceTransaction, sourceAccount);
            UpdateTransferLeg(destination, destinationTransaction, destinationAccount);

            return await SaveChangesAsync() > 0;
        }

        public Task<bool> DeleteTransferAsync(Guid userId, Guid transferId)
        {
            return RetryOnConflictAsync(() => TryDeleteTransferAsync(userId, transferId));
        }

        private async Task<bool> TryDeleteTransferAsync(Guid userId, Guid transferId)
        {
            List<Transaction> transactions = await DbContext.Transactions
                .Include(transaction => transaction.Account)
                .Where(transaction => transaction.TransferId == transferId
                    && transaction.Account.OwnerId == userId)
                .ToListAsync();
            if (transactions.Count == 0
                || transactions.Any(transaction => transaction.Account.IsDeleted)) // archived accounts are read-only
            {
                return false;
            }

            foreach (Transaction transaction in transactions)
            {
                transaction.Account.Balance -= transaction.Amount;
            }

            DbContext.Transactions.RemoveRange(transactions);
            return await SaveChangesAsync() > 0;
        }

        // Income/expense transactions may only use the user's own category of the matching type.
        private async Task<bool> UserCategoryMatchesAsync(Guid userId, Guid? categoryId, TransactionType transactionType)
        {
            CategoryType? expectedType = transactionType switch
            {
                TransactionType.Income => CategoryType.Income,
                TransactionType.Outcome => CategoryType.Outcome,
                _ => null
            };

            if (categoryId == null || expectedType == null)
            {
                return false;
            }

            return await DbContext.Categories
                .AnyAsync(category => category.Id == categoryId
                    && category.OwnerId == userId
                    && category.CategoryType == expectedType);
        }

        private static void UpdateTransferLeg(Transaction existing, Transaction replacement, Account account)
        {
            existing.TransactionType = TransactionType.Transfer;
            existing.Amount = replacement.Amount;
            existing.Description = replacement.Description;
            existing.DateCreated = replacement.DateCreated;
            existing.DateModified = replacement.DateModified;
            existing.Account = account;
            existing.AccountId = account.Id;
            existing.TransferId = replacement.TransferId;
            existing.ExchangeRate = replacement.ExchangeRate;
            existing.CategoryId = null;
        }
    }
}
