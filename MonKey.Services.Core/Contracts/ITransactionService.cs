namespace MonKey.Services.Core.Contracts
{
    using Models.Transaction;

    public interface ITransactionService
    {
        /// <summary>
        /// The user's transactions in [from, to). With <paramref name="accountId"/>, only that account's
        /// transactions, plus the other leg of its transfers.
        /// </summary>
        Task<IEnumerable<TransactionDto>> GetUserTransactionsAsync(Guid userId, DateTime from, DateTime to, Guid? accountId = null);

        Task<TransactionDto?> GetUserTransactionAsync(Guid userId, Guid transactionId);

        Task<IEnumerable<TransactionAccountDto>> GetUserAccountsAsync(Guid userId);

        Task<IEnumerable<TransactionCategoryDto>> GetUserCategoriesAsync(Guid userId);

        Task<bool> CreateTransactionAsync(Guid userId, CreateTransactionDto transactionDto);

        Task<bool> UpdateTransactionAsync(Guid userId, Guid transactionId, CreateTransactionDto transactionDto);

        Task<bool> DeleteTransactionAsync(Guid userId, Guid transactionId);

        Task<TransferTransactionDto?> GetUserTransferAsync(Guid userId, Guid transferId);

        Task<bool> CreateTransferAsync(Guid userId, CreateTransferDto transferDto);

        Task<bool> UpdateTransferAsync(Guid userId, Guid transferId, CreateTransferDto transferDto);

        Task<bool> DeleteTransferAsync(Guid userId, Guid transferId);
    }
}
