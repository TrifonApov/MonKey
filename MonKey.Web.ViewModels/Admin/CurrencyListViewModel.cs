namespace MonKey.Web.ViewModels.Admin
{
    public class CurrencyListViewModel
    {
        public AddCurrencyViewModel NewCurrency { get; set; } = new();

        public IReadOnlyList<CurrencyListItemViewModel> Currencies { get; set; } = [];
    }
}
