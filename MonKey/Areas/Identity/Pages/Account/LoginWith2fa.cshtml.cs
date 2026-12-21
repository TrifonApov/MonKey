namespace MonKey.Web.Areas.Identity.Pages.Account
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;

    /// <summary>
    /// Second step of signing in: the code from the authenticator app. Wrong codes count towards the lockout.
    /// </summary>
    public class LoginWith2faModel : PageModel
    {
        private readonly SignInManager<Data.Models.ApplicationUser> signInManager;

        public LoginWith2faModel(SignInManager<Data.Models.ApplicationUser> signInManager)
        {
            this.signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool RememberMe { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Only after a correct password (kept in a short-lived cookie).
            return await this.signInManager.GetTwoFactorAuthenticationUserAsync() is null
                ? this.RedirectToPage("./Login")
                : this.Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (await this.signInManager.GetTwoFactorAuthenticationUserAsync() is null)
            {
                return this.RedirectToPage("./Login");
            }

            if (!this.ModelState.IsValid)
            {
                return this.Page();
            }

            string code = this.Input.Code.Replace(" ", string.Empty).Replace("-", string.Empty);
            var result = await this.signInManager
                .TwoFactorAuthenticatorSignInAsync(code, this.RememberMe, rememberClient: false);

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

            this.ModelState.AddModelError(string.Empty, "This code is not correct. Wait for the next one and try again.");
            return this.Page();
        }

        public class InputModel
        {
            [Required]
            [StringLength(10, MinimumLength = 6, ErrorMessage = "The code has 6 digits.")]
            [Display(Name = "6-digit code")]
            public string Code { get; set; } = string.Empty;
        }
    }
}
