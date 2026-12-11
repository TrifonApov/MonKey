namespace MonKey.Web.ViewModels.Transaction
{
    using System.ComponentModel.DataAnnotations;
    using Data.Common;
    using Data.Models;
    using Microsoft.AspNetCore.Mvc;
    using MonKey.Web.ViewModels.Account;

    public class TransactionFormViewModel
    {
        [Required]
        [EnumDataType(typeof(TransactionType))]
        public TransactionType TransactionType { get; set; } = TransactionType.Outcome;

        [Required]
        [ModelBinder(BinderType = typeof(CultureAwareDecimalModelBinder))]
        [Range(typeof(decimal), "0.01", "999999999999.99", ParseLimitsInInvariantCulture = true)]
        public decimal Amount { get; set; }

        [Required]
        public Guid AccountId { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [StringLength(EntityValidation.Transaction.DescriptionNameMaxLength, MinimumLength = EntityValidation.Transaction.DescriptionNameMinLength)]
        public string? Description { get; set; }
    }
}
