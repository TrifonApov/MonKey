namespace MonKey.Services.Models.Transaction
{
    public class TransactionCategoryDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string CategoryType { get; set; } = null!;

        public string IconUrl { get; set; } = null!;

        public int TransactionsCount { get; set; }
    }
}
