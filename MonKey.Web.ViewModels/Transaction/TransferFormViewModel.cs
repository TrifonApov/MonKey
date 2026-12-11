namespace MonKey.Web.ViewModels.Transaction
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Mvc;
    using MonKey.Web.ViewModels.Account;

    public class TransferFormViewModel
    {
        [Required]
        public Guid SourceAccountId { get; set; }

        [Required]
        public Guid DestinationAccountId { get; set; }

        [Required]
        [ModelBinder(BinderType = typeof(CultureAwareDecimalModelBinder))]
        [Range(typeof(decimal), "0.01", "999999999999.99", ParseLimitsInInvariantCulture = true)]
        public decimal Amount { get; set; }

        [Required]
        [ModelBinder(BinderType = typeof(CultureAwareDecimalModelBinder))]
        [Range(typeof(decimal), "0.00000001", "9999999999.99999999", ParseLimitsInInvariantCulture = true)]
        public decimal ExchangeRate { get; set; } = 1m;

        [Required]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [StringLength(200)]
        public string? Description { get; set; }

        public string ReturnTo { get; set; } = "Transactions";
    }
}
