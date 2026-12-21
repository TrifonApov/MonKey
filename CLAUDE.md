# Mon(K)ey – project context

Personal money manager web app. Live at https://mon-k-ey.tryasp.net
Repo: github.com/TrifonApov/MonKey

## Stack
- ASP.NET MVC (.NET 10), Entity Framework Core, SQL Server, ASP.NET Identity
- Solution projects include MonKey.Data, MonKey.Data.Models, etc.
- Developed in Visual Studio Community 2026; Git via Visual Studio's Git UI (no Git Bash)
- NuGet packages: stay on .NET 10.x patch versions (e.g. 10.0.16), do NOT upgrade to v11

## Architecture
- Layers: Controller -> Service (MonKey.Services.Core) -> Repository (MonKey.Data/Repository) -> EF Core
- DTOs in MonKey.Services.Models, view models in MonKey.Web.ViewModels; AutoMapper via IMapFrom/IMapTo/IHaveCustomMappings
- Controllers inherit BaseController: [Authorize], [AutoValidateAntiforgeryToken], GetUserGuid(), BadRequestWithModelErrors() (JSON errors shape used by the modal JS)
- Ownership: every repository query for user data filters by OwnerId (userId is passed down from the controller); "not found" and "not yours" both return 404
- Services throw EntityNotFoundException / EntityPersistFailureException (DbUpdateException is wrapped); user-facing messages live in GCommon/OutputMessages
- Display-only view model properties need both [BindNever] and [ValidateNever] (non-nullable strings are implicitly [Required])

## Domain model
- ApplicationUser : IdentityUser – Birthdate, collection of Accounts
- Account – Guid Id, Name (unique per user), optional Description, Balance, FK to Currency
  - Balance is stored on the account and updated by transactions (not calculated); invariant: Balance = SUM(its transactions' Amount)
  - Balance is never edited directly: the opening balance is an Adjustment transaction ("Opening balance"); corrections go through Account/AdjustBalance
  - Simultaneous saves: Account.RowVersion makes EF reject a save based on outdated data. Every repository method that updates or deletes an Account wraps its load-change-save in RetryOnConflictAsync (BaseRepository), which clears the change tracker and runs it again; new ones must do the same
  - Edit changes only Name and Description; currency and owner never change
  - Each account has a single currency
  - Archive (the IsDeleted column = "archived"): hidden from account lists, pickers and totals; read-only (no edit, adjust, or changes to its transactions/transfers); history stays; can be restored
  - Delete permanently removes the account and its own transactions, but is blocked while the account has transfers (deleting a leg would change the other account) – archive instead
  - Names are unique per user including archived accounts; the name-taken error tells the user to restore the archived one
- Currency – Guid Id, Name (3-40 characters), Code (3 letters, unique, never changes after it's added)
  - Managed by admins on Admin > Currencies: add, rename, delete. A currency used by any account (archived too) can't be deleted; the Account FK is Restrict. The page shows only "In use" / "Not used", never which or how many accounts
  - The HasData seed is only the starting set: don't add currencies there (an admin may already have added the same code), use the page
- Transaction – single entity with Type enum: Income, Outcome, Transfer, Adjustment (no subclasses)
  - Amount is signed (DB check constraints: Income > 0, Outcome < 0, never 0)
  - Income/Outcome are always in the account's currency and have a category
  - Transfer = two Transaction rows (one per account) sharing a TransferId; exchange rate entered manually
  - Adjustment = opening balance or manual correction: no category (check constraint), any sign, not editable (delete to undo), excluded from income/expense totals and statistics
  - Created/modified dates set automatically
  - Dates are stored as the user's local wall-clock time (no offset). The server runs in +01:00 and users may be elsewhere, so never use DateTime.Now/Today for user-facing dates: inject IUserClock (MonKey.Services.Common; Now/Today in the user's zone). site.js stores the browser's IANA zone in the "tz" cookie; UserClock (MonKey/Infrastructure) validates it, fallback Europe/Sofia. DateModified (audit only) still uses server time
- Category – CategoryType limited to "Income" / "Outcome" (EF Core check constraint); references Icon table by FK (Restrict delete)
  - Owned per user (OwnerId); name unique per user + type; transactions may only use the user's own category of the matching type
  - New users get a copy of the default set (Services.Core/DefaultCategories) at registration; a failure is logged and doesn't block registration
  - A used category can't be deleted (CategoryInUseException) and its type can't be changed
- Icon – icon URLs, relative paths like /images/icons/Expenses/Books.png
- Seed data (currencies, icons) via HasData
- Services: AccountService, CategoryService, TransactionService, UserAdminService, CurrencyAdminService

## UI conventions
- Account create uses a modal popup with JS; account Details, Edit and Adjust balance are separate pages
- Transactions and transfers use modal popups
- Transactions page: periods Today / This Week / This Month / This Year / All Time, optional ?accountId= filter (own account only, archived allowed; includes the other leg of its transfers). Every link/form on the page keeps accountId; JS redirects after save/delete keep it via keepAccountFilter (site.js)
- Account cards show "Recent activity" (latest transactions of any type) with "View all transactions" -> Transactions?period=All Time&accountId=
- Destructive actions ask for confirmation before submitting. Account archive / delete permanently use showConfirmModal / confirmThenSubmit (site.js): a Bootstrap dialog whose confirm button is enabled only after an "I understand…" checkbox is ticked. Transaction/transfer/category deletes still use window.confirm
- Security headers (MonKey/Infrastructure/SecurityHeadersExtensions.cs) send a strict CSP: no inline `<script>` blocks, no `style="..."` attributes and no `onclick=` handlers – put JS in wwwroot/js and styles in CSS classes. Only external origins allowed: Google Fonts (fonts.googleapis.com / fonts.gstatic.com); a new CDN must be added to the CSP
- Errors: friendly Views/Shared/Error.cshtml via UseStatusCodePagesWithReExecute("/Home/Error/{0}") (404, 403, 429, 4xx, 500)

## Security
- Identity UI: only an allowlist of built-in pages is reachable (MonKey/Infrastructure/IdentityPagesExtensions.cs): Login, LoginWith2fa, LoginWithRecoveryCode, Register, Logout, Lockout, AccessDenied, Manage/Index, Manage/ChangePassword, Manage/TwoFactorAuthentication; every other Identity page is 404. A newly scaffolded or re-enabled Identity page must be added there. The Manage menu is our own Manage/_ManageNav.cshtml
- Admin area (MonKey/Areas/Admin, controllers inherit AdminController): UseHiddenAdminArea (MonKey/Infrastructure/AdminAreaExtensions.cs) answers 404 to everyone who is not an admin and checks the role in the DB on every request. The first admin is set by hand with Scripts/make-admin.sql, by user Id; never grant admin by email (emails are unverified). Admin pages must not show users' accounts, categories or transactions (the privacy page promises this). Admin actions are logged with the admin's and target's user id
- Two-step sign-in (authenticator app): our own pages LoginWith2fa, LoginWithRecoveryCode and Manage/TwoFactorAuthentication (one page: turn on, recovery codes, turn off; every change asks for the password). Optional for users; required for admins: the admin area redirects to the setup page until it is on, and admins can't turn it off. The QR code is drawn on the server (QRCoder), never by an outside service. Lost phone and recovery codes: Scripts/reset-two-factor.sql
- Identity's TwoFactorRecoveryCodeSignInAsync does not check the lockout: LoginWithRecoveryCode checks it itself; keep that
- asp-validation-summary: use "ModelOnly"; "All" renders an inline style that the CSP blocks
- Scripts/make-admin.sql is in git with a placeholder Id: never commit it with a real user Id
- Locking a user: ApplicationUser.LockedByAdminOn + LockoutEnd = max + new security stamp; admins can't be locked. A lock from wrong passwords uses only LockoutEnd
- Rate limiting (MonKey/Infrastructure/RateLimitingExtensions.cs), per client IP (the host passes the real visitor IP; X-Forwarded-For is empty, no proxy): POST Login 10/min, the 2FA code and recovery code pages 10/min together, POST Register 5/hour (50 in Development) -> 429 with Retry-After
- Sign-in cookie: 30-day sliding "Remember me", HttpOnly, SameSite=Lax, Secure always outside Development. Security stamp re-checked every 5 min: a password change or Manage > "Sign out everywhere" signs out other devices within minutes
- AllowedHosts: "mon-k-ey.tryasp.net;localhost" (appsettings.json), "*" in Development. A new domain/binding must be added there, or requests to it get 400
- CI build fails on vulnerable NuGet packages (`dotnet list package --vulnerable --include-transitive`); third-party GitHub Actions are locked to a commit SHA with the version in a comment; Dependabot (.github/dependabot.yml) opens weekly update PRs, major versions ignored

## Environments & deployment
- Connection strings in user secrets: DefaultConnection (local), MonsterASPNet (hosted)
- Hosted DB connections always use Encrypt=True without TrustServerCertificate (the server has a valid certificate); same for the DB_CONNECTION GitHub secret. Its password must be letters and digits only (the deploy script puts it in a PowerShell string)
- Hosting: MonsterASP.NET free plan, hosted MSSQL
- Workflow: feature branch -> PR -> merge to master -> GitHub Actions auto-deploys via Web Deploy and runs `dotnet ef database update` on the hosted DB
- Take a hosted DB backup before merging a migration that changes data
- master is protected by a GitHub ruleset; deploy secrets are in GitHub Actions secrets
- Logging: Serilog (MonKey/Infrastructure/LoggingExtensions.cs) writes console + daily files in {content root}/logs/monkey-yyyyMMdd.log, kept 14 days; levels in the "Serilog" section of appsettings. One line per request (path without query, status, ms, IP, X-Forwarded-For, user id). On the host, read them in the MonsterASP web dashboard file manager (no FTP). Web Deploy doesn't delete extra server files, so logs survive deploys. The privacy page mentions the logs and the 14 days
- RequireConfirmedEmail is off (no email confirmation for now); the free MonsterASP plan can't send email
- Dev DB is also reachable from a second PC over LAN / Tailscale
- While the app runs in Visual Studio, bin/Debug is locked: build and run dotnet ef with `--configuration Release`

## Status / next up
- Done: accounts CRUD, categories with types, transactions (create/edit/delete, daily/weekly/monthly/yearly views), transfers, deployment + CI/CD, "Remember me" (30-day sliding cookie), privacy page, account security review (ownership checks, validation, friendly error pages, balance adjustments, archive vs delete permanently), categories per user with a default set for new users, security headers (CSP, X-Content-Type-Options, X-Frame-Options, Referrer-Policy, Permissions-Policy) and ILogger error logging for failed saves, Serilog file logs readable on the host, security hardening (Identity page allowlist, rate limiting, sign out everywhere, cookie flags, AllowedHosts, vulnerable-package check, Dependabot), per-user time zone, admin role with Users page (lock/unlock), two-step sign-in, admin Currencies page
- Next: statistics pages (spending/income by account and category, with charts)
- When email is available (maybe MonsterASP premium plan): email confirmation, password reset, add those Identity pages to the allowlist
- Open issues:
  - Cookie consent: only essential/functional cookies are used (auth, antiforgery, tz), so a banner is probably not required – confirm
  - CORS is not needed (same-origin MVC app); don't add a CORS policy unless a cross-origin client appears
