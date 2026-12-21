namespace MonKey.Web.Infrastructure
{
    using System.Security.Claims;
    using Services.Core.Contracts;
    using static GCommon.ApplicationConstants;

    public static class AdminAreaExtensions
    {
        /// <summary>
        /// Answers 404 for the whole Admin area unless the visitor is an admin, so others can't
        /// tell that it exists. The role is checked in the database on every request: removing it
        /// works immediately, although the sign-in cookie still contains it for a few minutes.
        /// Must run after UseAuthentication and before UseAuthorization (which would redirect
        /// to the login page instead).
        /// </summary>
        public static IApplicationBuilder UseHiddenAdminArea(this IApplicationBuilder app)
        {
            return app.Use(async (context, next) =>
            {
                bool isAdminArea = string.Equals(
                    context.Request.RouteValues["area"] as string, AdminAreaName, StringComparison.OrdinalIgnoreCase);

                if (isAdminArea && !await IsAdminAsync(context))
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }

                await next();
            });
        }

        private static async Task<bool> IsAdminAsync(HttpContext context)
        {
            return context.User.IsInRole(AdminRoleName)
                   && Guid.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out Guid userId)
                   && await context.RequestServices
                       .GetRequiredService<IUserAdminService>()
                       .IsActiveAdminAsync(userId);
        }
    }
}
