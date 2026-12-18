namespace MonKey.Web.Infrastructure
{
    public static class SecurityHeadersExtensions
    {
        // Everything is served from our own origin except the Google Fonts stylesheet
        // (imported by site.css) and the font files it points to. No inline scripts or
        // style attributes: Bootstrap's data: SVG icons need img-src data:.
        private const string ContentSecurityPolicy =
            "default-src 'self'; " +
            "script-src 'self'{devScripts}; " +
            "style-src 'self' https://fonts.googleapis.com; " +
            "font-src 'self' https://fonts.gstatic.com; " +
            "img-src 'self' data:; " +
            "connect-src 'self'{devConnect}; " +
            "form-action 'self'; " +
            "frame-ancestors 'none'; " +
            "base-uri 'self'; " +
            "object-src 'none'";

        /// <summary>
        /// Adds security headers to every response (pages, static files, error pages).
        /// In Development the CSP also allows Visual Studio's Browser Link / hot reload,
        /// which load from and connect to other localhost ports.
        /// </summary>
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app, bool isDevelopment)
        {
            string csp = ContentSecurityPolicy
                .Replace("{devScripts}", isDevelopment ? " http://localhost:* https://localhost:*" : string.Empty)
                .Replace("{devConnect}", isDevelopment
                    ? " http://localhost:* https://localhost:* ws://localhost:* wss://localhost:*"
                    : string.Empty);

            return app.Use(async (context, next) =>
            {
                // OnStarting: the exception handler clears the response headers before
                // rendering the error page, so set them as late as possible.
                context.Response.OnStarting(() =>
                {
                    IHeaderDictionary headers = context.Response.Headers;
                    headers["Content-Security-Policy"] = csp;
                    headers["X-Content-Type-Options"] = "nosniff";
                    headers["X-Frame-Options"] = "DENY";
                    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                    headers["Cross-Origin-Opener-Policy"] = "same-origin";
                    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=(), unload=*";
                    return Task.CompletedTask;
                });

                await next();
            });
        }
    }
}
