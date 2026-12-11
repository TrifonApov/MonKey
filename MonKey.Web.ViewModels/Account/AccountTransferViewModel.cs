namespace MonKey.Web.ViewModels.Account
{
    public class AccountTransferViewModel
    {
        public Guid TransferId { get; set; }

        public bool IsEditable { get; set; }

        public string Description { get; set; } = null!;

        public DateTime DateCreated { get; set; }

        public decimal Amount { get; set; }

        public string CurrencyCode { get; set; } = null!;

        public bool IsOutgoing { get; set; }
    }
}
