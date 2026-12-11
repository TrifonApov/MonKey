namespace MonKey.Web.ViewModels.Transaction
{
    using Data.Models;
    using Services.AutoMapping;
    using Services.Models.Transaction;

    public class TransactionViewModel : IMapFrom<TransactionDto>
    {
        public Guid Id { get; set; }

        public Guid? TransferId { get; set; }

        public string? TransferFromAccountName { get; set; }

        public string? TransferToAccountName { get; set; }

        public decimal? CounterpartAmount { get; set; }

        public TransactionType TransactionType { get; set; }

        public decimal Amount { get; set; }

        public string? Description { get; set; }

        public DateTime DateCreated { get; set; }

        public string AccountName { get; set; } = null!;

        public string CurrencyCode { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public string? CategoryIconUrl { get; set; }
    }
}
