namespace MonKey.Web.ViewModels.Admin
{
    using System.ComponentModel.DataAnnotations;
    using static Data.Common.EntityValidation.Currency;

    public class AddCurrencyViewModel
    {
        [Required(ErrorMessage = "Enter a name.")]
        [StringLength(CurrencyNameMaxLength, MinimumLength = CurrencyNameMinLength,
            ErrorMessage = "The name must be between {2} and {1} characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Enter a code.")]
        [RegularExpression("[A-Za-z]{3}", ErrorMessage = "The code must be 3 letters, for example CHF.")]
        public string Code { get; set; } = null!;
    }
}
