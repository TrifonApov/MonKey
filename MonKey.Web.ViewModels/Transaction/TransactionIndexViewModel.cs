namespace MonKey.Web.ViewModels.Transaction
{
    public class TransactionIndexViewModel
    {
        public string Period { get; set; } = "Today";

        public int Offset { get; set; }

        public string PeriodLabel { get; set; } = null!;

        public IEnumerable<TransactionAccountViewModel> EurAccounts { get; set; } = [];

        public decimal EurTotalBalance { get; set; }

        public IEnumerable<TransactionViewModel> Transactions { get; set; } = [];
    }
}
