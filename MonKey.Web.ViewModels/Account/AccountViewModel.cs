namespace MonKey.Web.ViewModels.Account
{
    using Services.AutoMapping;
    using Services.Models.Account;

    public class AccountViewModel : IMapFrom<AccountDto>
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Balance { get; set; }

        public string CurrencyName { get; set; } = null!;

        public string CurrencyCode { get; set; } = null!;

        /// <summary>The latest transactions of any type (income, expense, transfer, adjustment).</summary>
        public IEnumerable<AccountActivityViewModel> RecentActivity { get; set; } = [];
    }
}
