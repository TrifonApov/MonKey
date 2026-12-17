namespace MonKey.Data.Repository.Contracts
{
    using Models;

    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetUserTransactionsAsync(Guid userId, DateTime from, DateTime to, Guid? accountId = null);

        Task<Transaction?> GetUserTransactionAsync(Guid userId, Guid transactionId);

        Task<IEnumerable<Account>> GetUserAccountsAsync(Guid userId);

        Task<IEnumerable<Category>> GetUserCategoriesAsync(Guid userId);

        Task<IDictionary<Guid, int>> GetCategoryTransactionCountsAsync(Guid userId);

        Task<bool> CreateTransactionAsync(Guid userId, Transaction transaction);

        Task<bool> UpdateTransactionAsync(Guid userId, Guid transactionId, Transaction transaction);

        Task<bool> DeleteTransactionAsync(Guid userId, Guid transactionId);

        Task<IEnumerable<Transaction>> GetUserTransferAsync(Guid userId, Guid transferId);

        Task<bool> CreateTransferAsync(Guid userId, Transaction sourceTransaction, Transaction destinationTransaction);

        Task<bool> UpdateTransferAsync(Guid userId, Guid transferId, Transaction sourceTransaction, Transaction destinationTransaction);

        Task<bool> DeleteTransferAsync(Guid userId, Guid transferId);
    }
}
