namespace MonKey.Web.ViewModels.Account
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
    using Services.AutoMapping;
    using Services.Models.Account;
    using static Data.Common.EntityValidation;

    public class AccountAdjustBalanceViewModel : IMapFrom<AccountDto>
    {
        // Display only: always reloaded from the database, never taken from the form.
        // [BindNever] stops binding; [ValidateNever] is also needed, otherwise the
        // non-nullable strings count as implicitly [Required] and fail every POST.
        [BindNever]
        [ValidateNever]
        public Guid Id { get; set; }

        [BindNever]
        [ValidateNever]
        public string Name { get; set; } = null!;

        [BindNever]
        [ValidateNever]
        public string CurrencyCode { get; set; } = null!;

        [BindNever]
        [ValidateNever]
        [Display(Name = "Current balance")]
        public decimal Balance { get; set; }

        [Required]
        [ModelBinder(BinderType = typeof(CultureAwareDecimalModelBinder))]
        [Range(typeof(decimal), Account.MinBalanceValue, Account.MaxBalanceValue, ParseLimitsInInvariantCulture = true)]
        [Display(Name = "Actual balance")]
        public decimal ActualBalance { get; set; }

        [StringLength(Transaction.DescriptionNameMaxLength, MinimumLength = Transaction.DescriptionNameMinLength)]
        [Display(Name = "Note (optional)")]
        public string? Note { get; set; }
    }
}
