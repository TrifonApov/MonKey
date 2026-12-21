namespace MonKey.Web.ViewModels.Admin
{
    public class CurrencyListItemViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Code { get; set; } = null!;

        public bool IsInUse { get; set; }
    }
}
