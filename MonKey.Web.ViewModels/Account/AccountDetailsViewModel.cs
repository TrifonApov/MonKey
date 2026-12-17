namespace MonKey.Web.ViewModels.Account
{
    using Services.AutoMapping;
    using Services.Models.Account;

    public class AccountDetailsViewModel : IMapFrom<AccountDto>
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Balance { get; set; }

        public string CurrencyCode { get; set; } = null!;

        public bool IsArchived { get; set; }

        /// <summary>Transfers with other accounts; permanent delete is only allowed at 0.</summary>
        public int TransferCount { get; set; }

        /// <summary>Shown in the delete confirmation, so the user knows what will be lost.</summary>
        public int TransactionCount { get; set; }

        public bool CanDeletePermanently => TransferCount == 0;
    }
}
