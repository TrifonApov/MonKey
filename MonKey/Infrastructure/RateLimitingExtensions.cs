namespace MonKey.Web.Infrastructure
{
    using System.Globalization;
    using System.Threading.RateLimiting;

    public static class RateLimitingExtensions
    {
        private const string LoginPath = "/Identity/Account/Login";
        private const string TwoFactorPath = "/Identity/Account/LoginWith2fa";
        private const string RecoveryCodePath = "/Identity/Account/LoginWithRecoveryCode";
        private const string RegisterPath = "/Identity/Account/Register";

        /// <summary>
        /// Limits sign-in and registration form posts per client IP (the host passes the real
        /// visitor IP, no proxy). Everything else is unlimited. Lockout still protects each
        /// account; this stops one IP from trying many accounts or mass-registering.
        /// Over the limit: 429 + Retry-After, shown as the friendly error page.
        /// </summary>
        public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services, bool isDevelopment)
        {
            return services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.OnRejected = (context, _) =>
                {
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan retryAfter))
                    {
                        context.HttpContext.Response.Headers.RetryAfter =
                            ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                    }

                    return ValueTask.CompletedTask;
                };

                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    if (!HttpMethods.IsPost(context.Request.Method))
                    {
                        return RateLimitPartition.GetNoLimiter(string.Empty);
                    }

                    string path = context.Request.Path.Value ?? string.Empty;
                    string ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                    if (path.Equals(LoginPath, StringComparison.OrdinalIgnoreCase))
                    {
                        return RateLimitPartition.GetFixedWindowLimiter("login:" + ip, _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0,
                        });
                    }

                    if (path.Equals(TwoFactorPath, StringComparison.OrdinalIgnoreCase)
                        || path.Equals(RecoveryCodePath, StringComparison.OrdinalIgnoreCase))
                    {
                        return RateLimitPartition.GetFixedWindowLimiter("2fa:" + ip, _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0,
                        });
                    }

                    if (path.Equals(RegisterPath, StringComparison.OrdinalIgnoreCase))
                    {
                        return RateLimitPartition.GetFixedWindowLimiter("register:" + ip, _ => new FixedWindowRateLimiterOptions
                        {
                            // Generous locally, so testing registration doesn't hit it.
                            PermitLimit = isDevelopment ? 50 : 5,
                            Window = TimeSpan.FromHours(1),
                            QueueLimit = 0,
                        });
                    }

                    return RateLimitPartition.GetNoLimiter(string.Empty);
                });
            });
        }
    }
}
