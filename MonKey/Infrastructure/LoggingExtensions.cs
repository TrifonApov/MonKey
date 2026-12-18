namespace MonKey.Web.Infrastructure
{
    using System.Security.Claims;
    using Serilog;
    using Serilog.Events;

    public static class LoggingExtensions
    {
        private const string FileOutputTemplate =
            "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}";

        /// <summary>
        /// Sends all ILogger output to the console and to daily files in {content root}/logs
        /// (monkey-yyyyMMdd.log), kept for 14 days. On the host the folder is visible in the
        /// MonsterASP file manager; it is outside wwwroot, so it is never served to browsers.
        /// Minimum levels come from the "Serilog" section of appsettings.json.
        /// </summary>
        public static WebApplicationBuilder AddFileLogging(this WebApplicationBuilder builder)
        {
            string logFile = Path.Combine(builder.Environment.ContentRootPath, "logs", "monkey-.log");

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File(
                    logFile,
                    outputTemplate: FileOutputTemplate,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14,
                    fileSizeLimitBytes: 10 * 1024 * 1024,
                    rollOnFileSizeLimit: true,
                    // IIS can briefly run the old and the new process side by side (deploy, recycle).
                    shared: true)
                .CreateLogger();

            builder.Services.AddSerilog();

            return builder;
        }

        /// <summary>
        /// One log line per request: method, path (no query string), status, duration,
        /// client IP and user id. Static files are skipped; 5xx and exceptions are errors.
        /// </summary>
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
        {
            return app.UseSerilogRequestLogging(options =>
            {
                options.MessageTemplate =
                    "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0} ms (ip {ClientIp}, forwarded-for {ForwardedFor}, user {UserId})";

                options.GetLevel = (context, _, exception) =>
                    exception != null || context.Response.StatusCode >= StatusCodes.Status500InternalServerError
                        ? LogEventLevel.Error
                        : Path.HasExtension(context.Request.Path.Value)
                            ? LogEventLevel.Debug // css, js, images: below the minimum level, not written
                            : LogEventLevel.Information;

                options.EnrichDiagnosticContext = (diagnosticContext, context) =>
                {
                    diagnosticContext.Set("ClientIp", context.Connection.RemoteIpAddress?.ToString());
                    // Set by a proxy in front of the app, if there is one: tells us whether
                    // ClientIp is the visitor or the proxy (needed before adding rate limiting).
                    diagnosticContext.Set("ForwardedFor", context.Request.Headers["X-Forwarded-For"].ToString());
                    diagnosticContext.Set("UserId", context.User.FindFirstValue(ClaimTypes.NameIdentifier));
                };
            });
        }
    }
}
