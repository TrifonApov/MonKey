namespace MonKey.Web.Areas.Identity.Pages.Account
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;

    /// <summary>
    /// Second step of signing in without the phone: a one-time recovery code.
    /// </summary>
    public class LoginWithRecoveryCodeModel : PageModel
    {
        private readonly SignInManager<Data.Models.ApplicationUser> signInManager;

        public LoginWithRecoveryCodeModel(SignInManager<Data.Models.ApplicationUser> signInManager)
        {
            this.signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Only after a correct password (kept in a short-lived cookie).
            return await this.signInManager.GetTwoFactorAuthenticationUserAsync() is null
                ? this.RedirectToPage("./Login")
                : this.Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await this.signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user is null)
            {
                return this.RedirectToPage("./Login");
            }

            // Identity checks this for app codes but not for recovery codes: without it, a user who
            // was locked after entering the password could still get in.
            if (await this.signInManager.UserManager.IsLockedOutAsync(user))
            {
                return this.RedirectToPage("./Lockout");
            }

            if (!this.ModelState.IsValid)
            {
                return this.Page();
            }

            string code = this.Input.RecoveryCode.Replace(" ", string.Empty);
            var result = await this.signInManager.TwoFactorRecoveryCodeSignInAsync(code);

            if (result.Succeeded)
            {
                return this.Url.IsLocalUrl(this.ReturnUrl)
                    ? this.LocalRedirect(this.ReturnUrl!)
                    : this.LocalRedirect(this.Url.Content("~/"));
            }

            if (result.IsLockedOut)
            {
                return this.RedirectToPage("./Lockout");
            }

            this.ModelState.AddModelError(string.Empty, "This recovery code is not correct or was already used.");
            return this.Page();
        }

        public class InputModel
        {
            [Required]
            [StringLength(50)]
            [Display(Name = "Recovery code")]
            public string RecoveryCode { get; set; } = string.Empty;
        }
    }
}
