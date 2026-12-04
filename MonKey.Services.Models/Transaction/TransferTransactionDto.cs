namespace MonKey.Services.Models.Transaction
{
    public class TransferTransactionDto
    {
        public Guid TransferId { get; set; }

        public Guid SourceAccountId { get; set; }

        public string SourceAccountName { get; set; } = null!;

        public string SourceCurrencyCode { get; set; } = null!;

        public Guid DestinationAccountId { get; set; }

        public string DestinationAccountName { get; set; } = null!;

        public string DestinationCurrencyCode { get; set; } = null!;

        public decimal Amount { get; set; }

        public decimal ExchangeRate { get; set; }

        public DateTime DateCreated { get; set; }

        public string? Description { get; set; }
    }
}
