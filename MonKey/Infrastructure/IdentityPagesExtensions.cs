namespace MonKey.Web.Infrastructure
{
    public static class IdentityPagesExtensions
    {
        // AddDefaultIdentity serves every built-in Identity UI page (ForgotPassword, Manage/Email,
        // DeletePersonalData...). Most need email, which the hosting can't send yet, or aren't
        // supported by the app, so only these are reachable; any other Identity page is a 404.
        // When email is available, add ForgotPassword/ResetPassword/ConfirmEmail... here.
        private static readonly HashSet<string> SupportedPages = new(StringComparer.OrdinalIgnoreCase)
        {
            "/Account/Login",
            "/Account/LoginWith2fa",
            "/Account/LoginWithRecoveryCode",
            "/Account/Register",
            "/Account/Logout",
            "/Account/Lockout",
            "/Account/AccessDenied",
            "/Account/Manage/Index",
            "/Account/Manage/ChangePassword",
            "/Account/Manage/TwoFactorAuthentication",
        };

        /// <summary>Must run after UseRouting (it reads the matched page).</summary>
        public static IApplicationBuilder UseSupportedIdentityPagesOnly(this IApplicationBuilder app)
        {
            return app.Use(async (context, next) =>
            {
                RouteValueDictionary routeValues = context.Request.RouteValues;

                if (string.Equals(routeValues["area"] as string, "Identity", StringComparison.OrdinalIgnoreCase)
                    && routeValues["page"] is string page
                    && !SupportedPages.Contains(page))
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }

                await next();
            });
        }
    }
}
