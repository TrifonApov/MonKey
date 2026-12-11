namespace MonKey.Services.Models.Transaction
{
    public class TransactionAccountDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public decimal Balance { get; set; }

        public string CurrencyCode { get; set; } = null!;
    }
}
