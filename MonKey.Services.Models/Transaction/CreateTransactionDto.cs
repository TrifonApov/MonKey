namespace MonKey.Services.Models.Transaction
{
    using Data.Models;

    public class CreateTransactionDto
    {
        public TransactionType TransactionType { get; set; }

        public decimal Amount { get; set; }

        public string? Description { get; set; }

        public DateTime DateCreated { get; set; }

        public Guid AccountId { get; set; }

        public Guid CategoryId { get; set; }
    }
}
