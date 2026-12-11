namespace MonKey.Web.ViewModels.Transaction
{
    public class TransactionPeriodBalanceViewModel
    {
        public string CurrencyCode { get; set; } = null!;

        public decimal TotalIncome { get; set; }

        public decimal TotalExpenses { get; set; }

        public decimal Difference { get; set; }
    }
}
