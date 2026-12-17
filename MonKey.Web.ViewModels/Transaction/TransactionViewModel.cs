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

        // For a transfer: true if either side's account is archived.
        // Archived accounts are read-only, so the row gets no Edit/Delete.
        public bool AccountIsArchived { get; set; }

        public string CurrencyCode { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public string? CategoryIconUrl { get; set; }
    }
}
