namespace MonKey.Web.ViewModels.Transaction
{
    public class TransactionIndexViewModel
    {
        public string Period { get; set; } = "Today";

        public int Offset { get; set; }

        public string PeriodLabel { get; set; } = null!;

        public IEnumerable<TransactionCurrencyBalanceViewModel> CurrencyBalances { get; set; } = [];

        public IEnumerable<TransactionPeriodBalanceViewModel> PeriodBalances { get; set; } = [];

        public IEnumerable<TransactionViewModel> Transactions { get; set; } = [];

        // Account filter (null = all accounts)
        public Guid? SelectedAccountId { get; set; }

        public string? SelectedAccountName { get; set; }

        public bool SelectedAccountIsArchived { get; set; }

        /// <summary>Options for the account filter: active accounts, plus the selected one if it is archived.</summary>
        public IEnumerable<TransactionAccountViewModel> FilterAccounts { get; set; } = [];

        /// <summary>"All Time" has no previous/next period, so the view hides the arrows.</summary>
        public bool IsAllTime { get; set; }
    }
}
