namespace MonKey.Web.Infrastructure
{
    using System.Security.Claims;
    using Services.Core.Contracts;
    using Services.Models.User;
    using static GCommon.ApplicationConstants;

    public static class AdminAreaExtensions
    {
        private const string TwoFactorSetupPath = "/Identity/Account/Manage/TwoFactorAuthentication";

        /// <summary>
        /// Answers 404 for the whole Admin area unless the visitor is an admin, so others can't
        /// tell that it exists. The role is checked in the database on every request: removing it
        /// works immediately, although the sign-in cookie still contains it for a few minutes.
        /// An admin without two-step sign-in is sent to the page where they turn it on.
        /// Must run after UseAuthentication and before UseAuthorization (which would redirect
        /// to the login page instead).
        /// </summary>
        public static IApplicationBuilder UseHiddenAdminArea(this IApplicationBuilder app)
        {
            return app.Use(async (context, next) =>
            {
                bool isAdminArea = string.Equals(
                    context.Request.RouteValues["area"] as string, AdminAreaName, StringComparison.OrdinalIgnoreCase);

                switch (isAdminArea ? await GetAdminAccessAsync(context) : AdminAccess.Allowed)
                {
                    case AdminAccess.Allowed:
                        await next();
                        break;
                    case AdminAccess.NeedsTwoFactor:
                        context.Response.Redirect(TwoFactorSetupPath);
                        break;
                    default:
                        context.Response.StatusCode = StatusCodes.Status404NotFound;
                        break;
                }
            });
        }

        private static async Task<AdminAccess> GetAdminAccessAsync(HttpContext context)
        {
            if (!context.User.IsInRole(AdminRoleName)
                || !Guid.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out Guid userId))
            {
                return AdminAccess.None;
            }

            return await context.RequestServices
                .GetRequiredService<IUserAdminService>()
                .GetAdminAccessAsync(userId);
        }
    }
}
