namespace MonKey.Web
{
    using Data.Models;
    using Data.Repository;
    using Infrastructure;
    using Infrastructure.Extensions;
    using Microsoft.AspNetCore.DataProtection;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using MonKey.Data;
    using Services.AutoMapping;
    using Services.Common;
    using Services.Core;
    using Services.Models.Account;
    using Serilog;
    using ViewModels.Account;

    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            builder.AddFileLogging();

            try
            {
                ConfigureAndRun(builder);
            }
            catch (Exception ex) when (ex is not HostAbortedException) // thrown on purpose by "dotnet ef"
            {
                // e.g. a missing connection string: without this the host only shows a generic 500.30 page
                Log.Fatal(ex, "The application failed to start.");
                throw;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void ConfigureAndRun(WebApplicationBuilder builder)
        {
            // Add services to the container.
            string connectionString = builder
                                          .Configuration
                                          .GetConnectionString("DefaultConnection") ??
                                      throw new InvalidOperationException(
                                          "Connection string 'DefaultConnection' not found.");
            
            AutoMapperConfig.RegisterMappings(typeof(AccountDto).Assembly, typeof(AccountViewModel).Assembly);

            builder.Services.AddDbContext<MonkeyDbContext>(options =>
                options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

            builder.Services.AddDataProtection()
                .PersistKeysToDbContext<MonkeyDbContext>()
                .SetApplicationName("MonKey");

            // HTTPS-only cookies in production; locally the "http" launch profile still needs to work.
            CookieSecurePolicy securePolicy = builder.Environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromDays(30);
                options.SlidingExpiration = true;
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = securePolicy;
            });

            builder.Services.AddAntiforgery(options => options.Cookie.SecurePolicy = securePolicy);

            // How often a sign-in cookie is re-checked against the user's security stamp. A password
            // change or "Sign out everywhere" changes the stamp, so other devices are signed out
            // within this time. The 30-day "Remember me" lifetime is not affected.
            builder.Services.Configure<SecurityStampValidatorOptions>(options =>
                options.ValidationInterval = TimeSpan.FromMinutes(5));

            builder.Services.AddAuthRateLimiting(builder.Environment.IsDevelopment());

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.RegisterRepositories(typeof(AccountRepository));
            builder.Services.RegisterUserServices(typeof(AccountService));

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IUserClock, UserClock>();

            //TODO: Add extensions in Monkey.Web.Infrastructure
            //builder.Services.AddTransient<IIdentitySeeder, IdentitySeeder>();

            //TODO: Slug
            //builder.Services.AddSingleton<ISlugGenerator, SlugGenerator>();

            builder.Services.AddDefaultIdentity<ApplicationUser>()
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<MonkeyDbContext>();

            // TODO: Add CORS Policy
            // builder.Services.AddCors(config =>
            // {
            //     public const string MvcDomainPolicyName = "AllowMvcDomain"; in ApplicationConstants.cs in Globally Common Project
            //     config.AddPolicy(MvcDomainPolicyName, corsPolicyBuilder =>
            //     {
            //         corsPolicyBuilder
            //             .WithOrigins("https://localhost:7180")
            //             .WithMethods("GET", "POST")
            //             .AllowAnyHeader();
            //     });
            // });

            builder.Services.AddControllersWithViews();

            builder.Services.AddSingleton(AutoMapperConfig.MapperInstance);

            builder.Services.Configure<IdentityOptions>(options =>
            {
                ConfigureIdentityOptions(builder.Configuration, options);
            });
            
            WebApplication app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseSecurityHeaders(app.Environment.IsDevelopment());

            app.UseHttpsRedirection();
            
            app.UseStaticFiles();

            // After static files (not logged); before status code pages, so the final status is logged.
            app.UseRequestLogging();

            app.UseRouting();
            
            // Re-execute (not redirect) so the URL stays the same and the browser
            // gets the real status code (404, 400...) instead of 302 + 200.
            app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");

            app.UseSupportedIdentityPagesOnly();

            app.UseRateLimiter();
            
            //TODO: app.UseCors(MvcDomainPolicyName);

            app.UseAuthentication();
            app.UseHiddenAdminArea();
            app.UseAuthorization();

            //TODO: Add extensions in Monkey.Web.Infrastructure
            //app.UseRoleSeeder();
            //app.UseAdminUserSeeder();

            app.MapStaticAssets();

            //TODO: Add controller routes for different areas and slug route too
            app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=User}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapRazorPages()
                .WithStaticAssets();

            app.Run();
        }

        private static void ConfigureIdentityOptions(ConfigurationManager configuration, IdentityOptions options)
        {
            // Password settings
            options.Password.RequireDigit = configuration.GetValue<bool>("Identity:Password:RequireDigit");
            options.Password.RequireLowercase = configuration.GetValue<bool>("Identity:Password:RequireLowercase");
            options.Password.RequireNonAlphanumeric = configuration.GetValue<bool>("Identity:Password:RequireNonAlphanumeric");
            options.Password.RequireUppercase = configuration.GetValue<bool>("Identity:Password:RequireUppercase");
            options.Password.RequiredLength = configuration.GetValue<int>("Identity:Password:RequiredLength");
            options.Password.RequiredUniqueChars = configuration.GetValue<int>("Identity:Password:RequiredUniqueChars");

            //  Sign-in settings
            options.SignIn.RequireConfirmedEmail = configuration.GetValue<bool>("Identity:SignIn:RequireConfirmedEmail");
            options.SignIn.RequireConfirmedPhoneNumber = configuration.GetValue<bool>("Identity:SignIn:RequireConfirmedPhoneNumber");
            options.SignIn.RequireConfirmedAccount = configuration.GetValue<bool>("Identity:SignIn:RequireConfirmedAccount");

            // Lockout settings
            options.Lockout.DefaultLockoutTimeSpan = configuration.GetValue<TimeSpan>("Identity:Lockout:DefaultLockoutTimeSpan");
            options.Lockout.MaxFailedAccessAttempts = configuration.GetValue<int>("Identity:Lockout:MaxFailedAccessAttempts");
            options.Lockout.AllowedForNewUsers = configuration.GetValue<bool>("Identity:Lockout:AllowedForNewUsers");

            // User settings
            options.User.RequireUniqueEmail = configuration.GetValue<bool>("Identity:User:RequireUniqueEmail");
        }
    }
}