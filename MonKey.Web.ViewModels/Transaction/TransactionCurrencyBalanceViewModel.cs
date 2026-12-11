namespace MonKey.Web.ViewModels.Transaction
{
    public class TransactionCurrencyBalanceViewModel
    {
        public string CurrencyCode { get; set; } = null!;

        public decimal TotalBalance { get; set; }

        public IEnumerable<TransactionAccountViewModel> Accounts { get; set; } = [];
    }
}
