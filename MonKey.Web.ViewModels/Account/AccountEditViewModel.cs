namespace MonKey.Web.ViewModels.Account
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
    using Services.AutoMapping;
    using Services.Models.Account;
    using static Data.Common.EntityValidation.Account;

    public class AccountEditViewModel : IMapFrom<AccountDto>, IMapTo<UpdateAccountDto>
    {
        // Display only: the account id comes from the route, the rest is reloaded
        // from the database. [BindNever] keeps them out of what a POST can set.
        // [ValidateNever] as well: [BindNever] alone does not skip validation.
        [BindNever]
        [ValidateNever]
        public Guid Id { get; set; }

        [BindNever]
        [ValidateNever]
        public decimal Balance { get; set; }

        [BindNever]
        [ValidateNever]
        public string? CurrencyCode { get; set; }

        [Required]
        [StringLength(AccountNameMaxLength, MinimumLength = AccountNameMinLength)]
        [Display(Name = "Account Name")]
        public string Name { get; set; } = null!;

        [StringLength(DescriptionNameMaxLength, MinimumLength = DescriptionNameMinLength)]
        [Display(Name = "Account Description (optional)")]
        public string? Description { get; set; }
    }
}
