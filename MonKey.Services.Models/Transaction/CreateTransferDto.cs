namespace MonKey.Services.Models.Transaction
{
    public class CreateTransferDto
    {
        public Guid SourceAccountId { get; set; }

        public Guid DestinationAccountId { get; set; }

        public decimal Amount { get; set; }

        public decimal ExchangeRate { get; set; }

        public DateTime DateCreated { get; set; }

        public string? Description { get; set; }
    }
}
