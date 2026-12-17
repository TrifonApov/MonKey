# Mon(K)ey – project context

Personal money manager web app. Live at https://mon-k-ey.tryasp.net
Repo: github.com/TrifonApov/MonKey

## Stack
- ASP.NET MVC (.NET 10), Entity Framework Core, SQL Server, ASP.NET Identity
- Solution projects include MonKey.Data, MonKey.Data.Models, etc.
- Developed in Visual Studio Community 2026; Git via Visual Studio's Git UI (no Git Bash)
- NuGet packages: stay on .NET 10.x patch versions (e.g. 10.0.16), do NOT upgrade to v11

## Domain model
- ApplicationUser : IdentityUser – Birthdate, collection of Accounts
- Account – Guid Id, Name (unique per user), optional Description, Balance, FK to Currency
  - Balance is stored on the account and updated by transactions (not calculated)
  - Each account has a single currency; no soft delete for accounts for now
- Currency – Guid Id, Name, Code
- Transaction – single entity with Type enum: Income, Outcome, Transfer (no subclasses)
  - Amount is signed
  - Income/Outcome are always in the account's currency
  - Transfer = two Transaction rows (one per account) sharing a TransferId; exchange rate entered manually
  - Created/modified dates set automatically
- Category – CategoryType limited to "Income" / "Outcome" (EF Core check constraint); references Icon table by FK (Restrict delete)
- Icon – icon URLs, relative paths like /images/icons/Expenses/Books.png
- Seed data (currencies, icons) via HasData
- Services: ICategoryService / CategoryService; TransactionService planned

## UI conventions
- Account create/edit/delete/details use modal popups with JS, not separate pages
- Same approach preferred for transactions

## Environments & deployment
- Connection strings in user secrets: DefaultConnection (local), MonsterASPNet (hosted)
- Hosting: MonsterASP.NET free plan, hosted MSSQL
- Workflow: feature branch -> PR -> merge to master -> GitHub Actions auto-deploys via Web Deploy
- master is protected by a GitHub ruleset; deploy secrets are in GitHub Actions secrets
- RequireConfirmedEmail is off (no email confirmation for now)
- Dev DB is also reachable from a second PC over LAN / Tailscale

## Status / next up
- Done: accounts CRUD, categories with types, deployment + CI/CD
- Next: transaction create/edit/delete; transaction views (daily/weekly/monthly/yearly, filter by type)
- Later: statistics pages (spending/income by account and category, with charts)
- Open issues: "Remember me" doesn't persist login after restart; need a GDPR/cookie consent message; security review (CORS etc.)
