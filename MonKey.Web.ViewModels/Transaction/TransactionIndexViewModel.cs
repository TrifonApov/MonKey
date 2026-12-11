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
    }
}
