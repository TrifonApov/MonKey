namespace MonKey.Web.ViewModels.Account
{
    /// <summary>
    /// One row of "Recent activity" on an account card: any transaction type.
    /// </summary>
    public class AccountActivityViewModel
    {
        public bool IsTransfer => TransferId.HasValue;

        /// <summary>Set for transfers only; they can be edited/deleted from the card.</summary>
        public Guid? TransferId { get; set; }

        /// <summary>Transfer with both legs present and no archived account involved.</summary>
        public bool IsEditable { get; set; }

        // The other account is archived: archived accounts are read-only,
        // so this transfer can be neither edited nor deleted.
        public bool IsReadOnly { get; set; }

        public string Description { get; set; } = null!;

        public DateTime DateCreated { get; set; }

        /// <summary>Always positive; the sign comes from <see cref="IsOutgoing"/>.</summary>
        public decimal Amount { get; set; }

        public string CurrencyCode { get; set; } = null!;

        public bool IsOutgoing { get; set; }
    }
}
