namespace MonKey.Web.Areas.Identity.Pages.Account.Manage
{
    using GCommon;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using QRCoder;

    /// <summary>
    /// Turns two-step sign-in (authenticator app) on and off. Every change asks for the password,
    /// so someone who finds an open session can't lock the owner out or weaken the account.
    /// The key and the recovery codes are shown only in the response to such a request.
    /// </summary>
    [Authorize]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class TwoFactorAuthenticationModel : PageModel
    {
        private const string Issuer = "MonKey";
        private const int RecoveryCodeCount = 10;

        private readonly UserManager<Data.Models.ApplicationUser> userManager;
        private readonly SignInManager<Data.Models.ApplicationUser> signInManager;
        private readonly ILogger<TwoFactorAuthenticationModel> logger;

        public TwoFactorAuthenticationModel(
            UserManager<Data.Models.ApplicationUser> userManager,
            SignInManager<Data.Models.ApplicationUser> signInManager,
            ILogger<TwoFactorAuthenticationModel> logger)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.logger = logger;
        }

        [TempData]
        public string? StatusMessage { get; set; }

        public bool IsEnabled { get; private set; }

        public bool IsAdmin { get; private set; }

        public int RecoveryCodesLeft { get; private set; }

        /// <summary>The form that asks for the code from the app is shown.</summary>
        public bool IsConfirming { get; private set; }

        public string? SharedKey { get; private set; }

        public string? QrCodeImage { get; private set; }

        public IEnumerable<string>? RecoveryCodes { get; private set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await this.userManager.GetUserAsync(this.User);
            return user is null ? this.NotFound() : await this.ShowAsync(user);
        }

        /// <summary>Step 1: a new key, shown as a QR code.</summary>
        public async Task<IActionResult> OnPostStartAsync(string? password)
        {
            var user = await this.userManager.GetUserAsync(this.User);
            if (user is null)
            {
                return this.NotFound();
            }

            if (user.TwoFactorEnabled || !await this.CheckPasswordAsync(user, password))
            {
                return await this.ShowAsync(user);
            }

            await this.userManager.ResetAuthenticatorKeyAsync(user);
            await this.signInManager.RefreshSignInAsync(user); // the new key changed the security stamp

            string key = await this.userManager.GetAuthenticatorKeyAsync(user)
                         ?? throw new InvalidOperationException("The authenticator key was not saved.");
            this.SharedKey = string.Join(' ', key.Chunk(4).Select(chunk => new string(chunk))).ToLowerInvariant();
            this.QrCodeImage = CreateQrCode(user.Email ?? string.Empty, key);
            this.IsConfirming = true;

            return await this.ShowAsync(user);
        }

        /// <summary>Step 2: turned on only after the app shows a correct code.</summary>
        public async Task<IActionResult> OnPostEnableAsync(string? code)
        {
            var user = await this.userManager.GetUserAsync(this.User);
            if (user is null)
            {
                return this.NotFound();
            }

            if (user.TwoFactorEnabled)
            {
                return this.RedirectToPage();
            }

            string cleanCode = (code ?? string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty);
            bool isValid = await this.userManager.VerifyTwoFactorTokenAsync(
                user, this.userManager.Options.Tokens.AuthenticatorTokenProvider, cleanCode);

            if (!isValid)
            {
                // The key isn't shown again here: this request didn't include the password.
                this.IsConfirming = true;
                this.ModelState.AddModelError(string.Empty, "This code is not correct. Wait for the next one and try again.");
                return await this.ShowAsync(user);
            }

            await this.userManager.SetTwoFactorEnabledAsync(user, true);
            await this.signInManager.RefreshSignInAsync(user);
            this.logger.LogInformation("User {TargetUserId} turned on two-step sign-in.", user.Id);
            this.RecoveryCodes = await this.userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount);

            return await this.ShowAsync(user);
        }

        public async Task<IActionResult> OnPostRecoveryCodesAsync(string? password)
        {
            var user = await this.userManager.GetUserAsync(this.User);
            if (user is null)
            {
                return this.NotFound();
            }

            if (user.TwoFactorEnabled && await this.CheckPasswordAsync(user, password))
            {
                this.RecoveryCodes = await this.userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount);
            }

            return await this.ShowAsync(user);
        }

        public async Task<IActionResult> OnPostDisableAsync(string? password)
        {
            var user = await this.userManager.GetUserAsync(this.User);
            if (user is null)
            {
                return this.NotFound();
            }

            if (await this.userManager.IsInRoleAsync(user, ApplicationConstants.AdminRoleName))
            {
                this.ModelState.AddModelError(string.Empty, "Admins can't turn off two-step sign-in.");
                return await this.ShowAsync(user);
            }

            if (!user.TwoFactorEnabled || !await this.CheckPasswordAsync(user, password))
            {
                return await this.ShowAsync(user);
            }

            await this.userManager.SetTwoFactorEnabledAsync(user, false);
            await this.signInManager.RefreshSignInAsync(user);
            this.logger.LogInformation("User {TargetUserId} turned off two-step sign-in.", user.Id);

            this.StatusMessage = "Two-step sign-in is off.";
            return this.RedirectToPage();
        }

        private async Task<IActionResult> ShowAsync(Data.Models.ApplicationUser user)
        {
            this.IsEnabled = user.TwoFactorEnabled;
            this.IsAdmin = await this.userManager.IsInRoleAsync(user, ApplicationConstants.AdminRoleName);
            this.RecoveryCodesLeft = this.IsEnabled ? await this.userManager.CountRecoveryCodesAsync(user) : 0;

            return this.Page();
        }

        private async Task<bool> CheckPasswordAsync(Data.Models.ApplicationUser user, string? password)
        {
            // Wrong passwords count towards the lockout, like on the sign-in page.
            var result = await this.signInManager
                .CheckPasswordSignInAsync(user, password ?? string.Empty, lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                this.ModelState.AddModelError(string.Empty, result.IsLockedOut
                    ? "Too many wrong passwords. Please try again in a few minutes."
                    : "The password is not correct.");
            }

            return result.Succeeded;
        }

        private static string CreateQrCode(string email, string key)
        {
            string uri = $"otpauth://totp/{Issuer}:{Uri.EscapeDataString(email)}?secret={key}&issuer={Issuer}&digits=6";

            using QRCodeData data = QRCodeGenerator.GenerateQrCode(uri, QRCodeGenerator.ECCLevel.M);
            using PngByteQRCode qrCode = new(data);

            // An embedded image (data:), so the key is never part of a URL that could be logged.
            return "data:image/png;base64," + Convert.ToBase64String(qrCode.GetGraphic(6));
        }
    }
}
