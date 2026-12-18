namespace MonKey.Controllers
{
    using AutoMapper;
    using Microsoft.AspNetCore.Mvc;
    using MonKey.Data.Models;
    using MonKey.Services.Common;
    using MonKey.Services.Core.Contracts;
    using MonKey.Services.Models.Transaction;
    using MonKey.Web.ViewModels.Transaction;
    using static GCommon.ApplicationConstants;

    public class TransactionController : BaseController
    {
        private readonly ITransactionService transactionService;
        private readonly IAccountService accountService;
        private readonly IMapper mapper;
        private readonly IUserClock userClock;

        public TransactionController(
            ITransactionService transactionService,
            IAccountService accountService,
            IMapper mapper,
            IUserClock userClock)
        {
            this.transactionService = transactionService;
            this.accountService = accountService;
            this.mapper = mapper;
            this.userClock = userClock;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? period = "Today", int offset = 0, DateTime? date = null, Guid? accountId = null)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            string selectedPeriod = TransactionPeriods
                .FirstOrDefault(value => string.Equals(value, period, StringComparison.OrdinalIgnoreCase)) ?? "Today";

            DateTime today = userClock.Today;
            if (selectedPeriod == "Today" && date.HasValue)
            {
                offset = (date.Value.Date - today).Days;
            }

            if (selectedPeriod == AllTimePeriod)
            {
                offset = 0; // there is no previous/next "all time"
            }

            if (offset is < -TransactionPeriodOffsetLimit or > TransactionPeriodOffsetLimit)
            {
                return BadRequest();
            }

            DateTime from;
            DateTime to;
            string label;
            
            try
            {
                (from, to, label) = GetPeriodRange(selectedPeriod, today, offset);
            }
            catch (ArgumentOutOfRangeException)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();

            // Account filter: must be one of the user's accounts (archived ones included,
            // so their history can still be viewed). Someone else's id is a 404.
            Services.Models.Account.AccountDto? selectedAccount = null;
            if (accountId.HasValue)
            {
                selectedAccount = await accountService.GetUserAccountByIdAsync(userId, accountId.Value);
                if (selectedAccount == null)
                {
                    return NotFound();
                }
            }

            TransactionDto[] transactions = (await transactionService
                .GetUserTransactionsAsync(userId, from, to, selectedAccount?.Id)).ToArray();
            IEnumerable<TransactionViewModel> transactionViewModels = CreateTransactionViewModels(transactions);
            IEnumerable<TransactionAccountDto> accounts = await transactionService.GetUserAccountsAsync(userId);
            IEnumerable<TransactionCurrencyBalanceViewModel> currencyBalances = accounts
                .Where(account => account.Balance != 0)
                .GroupBy(account => account.CurrencyCode, StringComparer.OrdinalIgnoreCase)
                .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
                .Select(group => new TransactionCurrencyBalanceViewModel
                {
                    CurrencyCode = group.Key,
                    TotalBalance = group.Sum(account => account.Balance),
                    Accounts = mapper.Map<IEnumerable<TransactionAccountViewModel>>(group)
                })
                .ToArray();

            // Filtered: only the selected account's currency. Its income/expenses are already
            // the only ones counted, because transfer legs of other accounts are type Transfer.
            IEnumerable<string> periodCurrencies = selectedAccount != null
                ? [selectedAccount.CurrencyCode]
                : accounts
                    .Select(account => account.CurrencyCode)
                    .Concat(transactions.Select(transaction => transaction.CurrencyCode));

            IEnumerable<TransactionPeriodBalanceViewModel> periodBalances = periodCurrencies
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(currencyCode => currencyCode, StringComparer.OrdinalIgnoreCase)
                .Select(currencyCode =>
                {
                    TransactionDto[] currencyTransactions = transactions
                        .Where(transaction => string.Equals(transaction.CurrencyCode, currencyCode, StringComparison.OrdinalIgnoreCase)
                            && transaction.TransactionType is TransactionType.Income or TransactionType.Outcome)
                        .ToArray();
                    decimal totalIncome = currencyTransactions
                        .Where(transaction => transaction.TransactionType == TransactionType.Income)
                        .Sum(transaction => Math.Abs(transaction.Amount));
                    decimal totalExpenses = currencyTransactions
                        .Where(transaction => transaction.TransactionType == TransactionType.Outcome)
                        .Sum(transaction => Math.Abs(transaction.Amount));

                    return new TransactionPeriodBalanceViewModel
                    {
                        CurrencyCode = currencyCode,
                        TotalIncome = totalIncome,
                        TotalExpenses = totalExpenses,
                        Difference = totalIncome - totalExpenses
                    };
                })
                .ToArray();

            TransactionIndexViewModel model = new()
            {
                Period = selectedPeriod,
                Offset = offset,
                PeriodLabel = label,
                CurrencyBalances = currencyBalances,
                PeriodBalances = periodBalances,
                Transactions = transactionViewModels,
                IsAllTime = selectedPeriod == AllTimePeriod,
                SelectedAccountId = selectedAccount?.Id,
                SelectedAccountName = selectedAccount?.Name,
                SelectedAccountIsArchived = selectedAccount?.IsArchived == true,
                FilterAccounts = BuildFilterAccounts(accounts, selectedAccount)
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Transfer(Guid? sourceAccountId = null, string returnTo = "Transactions")
        {
            Guid userId = GetUserGuid();
            IEnumerable<TransactionAccountDto> accounts = await transactionService.GetUserAccountsAsync(userId);
            return Json(new { accounts, sourceAccountId, returnTo });
        }

        [HttpPost]
        public async Task<IActionResult> Transfer(TransferFormViewModel model)
        {
            Guid userId = GetUserGuid();

            IEnumerable<TransactionAccountDto> accounts = await transactionService
                .GetUserAccountsAsync(userId);

            TransactionAccountDto? source = accounts
                .FirstOrDefault(account => account.Id == model.SourceAccountId);

            TransactionAccountDto? destination = accounts
                .FirstOrDefault(account => account.Id == model.DestinationAccountId);

            if (source == null)
            {
                ModelState.AddModelError(nameof(model.SourceAccountId), "Select an account you own.");
            }

            if (destination == null)
            {
                ModelState.AddModelError(nameof(model.DestinationAccountId), "Select an account you own.");
            }
            else if (model.SourceAccountId == model.DestinationAccountId)
            {
                ModelState.AddModelError(nameof(model.DestinationAccountId), "Choose a different destination account.");
            }

            bool sameCurrency = source != null && destination != null
                && string.Equals(source.CurrencyCode, destination.CurrencyCode, StringComparison.OrdinalIgnoreCase);
            if (!sameCurrency && model.ExchangeRate <= 0)
            {
                ModelState.AddModelError(nameof(model.ExchangeRate), "Enter a positive exchange rate.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    errors = ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(entry => entry.Key, entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray())
                });
            }

            decimal exchangeRate = sameCurrency ? 1m : model.ExchangeRate;
            decimal destinationAmount = Math.Round(model.Amount * exchangeRate, 2, MidpointRounding.AwayFromZero);
            if (destinationAmount is <= 0 or > 999999999999.99m)
            {
                return BadRequest(new
                {
                    errors = new Dictionary<string, string[]>
                    {
                        [nameof(model.ExchangeRate)] = ["The converted amount must be between 0.01 and 999999999999.99."]
                    }
                });
            }

            bool created = await transactionService
                .CreateTransferAsync(userId, CreateTransferDtoFrom(model, exchangeRate));
            if (!created)
            {
                return BadRequest(new { errors = new Dictionary<string, string[]> { [nameof(model.SourceAccountId)] = ["Could not create the transfer. Check the selected accounts."] } });
            }

            return Ok(new { redirectUrl = GetTransferRedirectUrl(model.ReturnTo, model.DateCreated) });
        }

        [HttpGet]
        public async Task<IActionResult> EditTransfer(Guid transferId, string returnTo = "Transactions")
        {
            if (transferId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();
                          
            TransferTransactionDto? transfer = await transactionService.GetUserTransferAsync(userId, transferId);
            if (transfer == null)
            {
                return NotFound();
            }

            IEnumerable<TransactionAccountDto> accounts = await transactionService.GetUserAccountsAsync(userId);
            return Json(new { accounts, transfer, returnTo = NormalizeTransferReturnTo(returnTo) });
        }

        [HttpPost]
        public async Task<IActionResult> EditTransfer(Guid transferId, TransferFormViewModel model)
        {
            if (transferId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();
            IEnumerable<TransactionAccountDto> accounts = await transactionService.GetUserAccountsAsync(userId);
            TransactionAccountDto? source = accounts.FirstOrDefault(account => account.Id == model.SourceAccountId);
            TransactionAccountDto? destination = accounts.FirstOrDefault(account => account.Id == model.DestinationAccountId);

            if (source == null)
            {
                ModelState.AddModelError(nameof(model.SourceAccountId), "Select an account you own.");
            }

            if (destination == null)
            {
                ModelState.AddModelError(nameof(model.DestinationAccountId), "Select an account you own.");
            }
            else if (model.SourceAccountId == model.DestinationAccountId)
            {
                ModelState.AddModelError(nameof(model.DestinationAccountId), "Choose a different destination account.");
            }

            bool sameCurrency = source != null && destination != null
                && string.Equals(source.CurrencyCode, destination.CurrencyCode, StringComparison.OrdinalIgnoreCase);
            if (!sameCurrency && model.ExchangeRate <= 0)
            {
                ModelState.AddModelError(nameof(model.ExchangeRate), "Enter a positive exchange rate.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    errors = ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(entry => entry.Key, entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray())
                });
            }

            decimal exchangeRate = sameCurrency ? 1m : model.ExchangeRate;
            decimal destinationAmount = Math.Round(model.Amount * exchangeRate, 2, MidpointRounding.AwayFromZero);
            if (destinationAmount is <= 0 or > 999999999999.99m)
            {
                return BadRequest(new
                {
                    errors = new Dictionary<string, string[]>
                    {
                        [nameof(model.ExchangeRate)] = ["The converted amount must be between 0.01 and 999999999999.99."]
                    }
                });
            }

            bool updated = await transactionService.UpdateTransferAsync(userId, transferId, CreateTransferDtoFrom(model, exchangeRate));
            if (!updated)
            {
                return NotFound();
            }

            return Ok(new { redirectUrl = GetTransferRedirectUrl(model.ReturnTo, model.DateCreated) });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTransfer(Guid transferId, string period = "Today", int offset = 0, string returnTo = "Transactions")
        {
            if (transferId == Guid.Empty || offset is < -TransactionPeriodOffsetLimit or > TransactionPeriodOffsetLimit)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();
            bool deleted = await transactionService.DeleteTransferAsync(userId, transferId);
            if (!deleted)
            {
                return NotFound();
            }

            if (NormalizeTransferReturnTo(returnTo) == "Accounts")
            {
                return Ok(new { redirectUrl = Url.Action("Index", "Account") });
            }

            string selectedPeriod = TransactionPeriods.FirstOrDefault(value =>
                string.Equals(value, period, StringComparison.OrdinalIgnoreCase)) ?? "Today";
            return Ok(new { redirectUrl = Url.Action(nameof(Index), new { period = selectedPeriod, offset }) });
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            Guid userId = GetUserGuid();

            IEnumerable<TransactionAccountDto> accounts = await transactionService
                .GetUserAccountsAsync(userId);
            IEnumerable<TransactionCategoryDto> categories = await transactionService
                .GetUserCategoriesAsync(userId);

            return Json(new { accounts, categories });
        }

        [HttpPost]
        public async Task<IActionResult> Create(TransactionFormViewModel model)
        {
            Guid userId = GetUserGuid();

            AddTransactionValidationErrors(model);

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    errors = ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(
                            entry => entry.Key,
                            entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray()),
                });
            }

            CreateTransactionDto transactionDto = CreateTransactionDtoFrom(model);
            
            bool created = await transactionService
                .CreateTransactionAsync(userId, transactionDto);
            
            if (!created)
            {
                return BadRequest(new
                {
                    errors = new Dictionary<string, string[]>
                    {
                        [nameof(model.AccountId)] = ["Select a valid account and category."],
                        [nameof(model.CategoryId)] = ["Select a valid account and category."]
                    }
                });
            }

            int dayOffset = (model.DateCreated.Date - userClock.Today).Days;
            return Ok(new { redirectUrl = Url.Action(nameof(Index), new { period = "Today", offset = dayOffset }) });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid transactionId)
        {
            if (transactionId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();
           
            TransactionDto? transaction = await transactionService
                .GetUserTransactionAsync(userId, transactionId);

            if (transaction == null)
            {
                return NotFound();
            }

            if (transaction.TransferId.HasValue || transaction.TransactionType == TransactionType.Adjustment)
            {
                return BadRequest();
            }

            IEnumerable<TransactionAccountDto> accounts = await transactionService
                .GetUserAccountsAsync(userId);

            IEnumerable<TransactionCategoryDto> categories = await transactionService
                .GetUserCategoriesAsync(userId);

            return Json(new { accounts, categories, transaction });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid transactionId, TransactionFormViewModel model)
        {
            if (transactionId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();
            
            AddTransactionValidationErrors(model);

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    errors = ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(
                            entry => entry.Key,
                            entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray()),
                });
            }

            CreateTransactionDto transactionDto = CreateTransactionDtoFrom(model);
            
            bool updated = await transactionService
                .UpdateTransactionAsync(userId, transactionId, transactionDto);
            
            if (!updated)
            {
                return BadRequest(new
                {
                    errors = new Dictionary<string, string[]>
                    {
                        [nameof(model.AccountId)] = ["Select a valid account and category."],
                        [nameof(model.CategoryId)] = ["Select a valid account and category."]
                    }
                });
            }

            int dayOffset = (model.DateCreated.Date - userClock.Today).Days;
            return Ok(new { redirectUrl = Url.Action(nameof(Index), new { period = "Today", offset = dayOffset }) });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid transactionId, string period = "Today", int offset = 0)
        {
            if (transactionId == Guid.Empty || offset is < -TransactionPeriodOffsetLimit or > TransactionPeriodOffsetLimit)
            {
                return BadRequest();
            }

            string selectedPeriod = TransactionPeriods.FirstOrDefault(value =>
                string.Equals(value, period, StringComparison.OrdinalIgnoreCase)) ?? "Today";
            
            Guid userId = GetUserGuid();
            
            bool deleted = await transactionService
                .DeleteTransactionAsync(userId, transactionId);
           
            if (!deleted)
            {
                return NotFound();
            }

            return Ok(new { redirectUrl = Url.Action(nameof(Index), new { period = selectedPeriod, offset }) });
        }

        private IEnumerable<TransactionViewModel> CreateTransactionViewModels(IEnumerable<TransactionDto> transactions)
        {
            TransactionDto[] transactionArray = transactions.ToArray();
            List<TransactionViewModel> result = mapper.Map<List<TransactionViewModel>>(
                transactionArray.Where(transaction => transaction.TransferId == null));

            foreach (IGrouping<Guid, TransactionDto> transferGroup in transactionArray
                .Where(transaction => transaction.TransferId.HasValue)
                .GroupBy(transaction => transaction.TransferId!.Value))
            {
                TransactionDto? source = transferGroup.FirstOrDefault(transaction => transaction.Amount < 0);
                TransactionDto? destination = transferGroup.FirstOrDefault(transaction => transaction.Amount > 0);
                TransactionDto primaryLeg = source ?? transferGroup.First();
                TransactionViewModel transferViewModel = mapper.Map<TransactionViewModel>(primaryLeg);
                transferViewModel.TransferFromAccountName = TransferAccountLabel(source);
                transferViewModel.TransferToAccountName = TransferAccountLabel(destination);
                transferViewModel.AccountIsArchived = source?.AccountIsArchived == true || destination?.AccountIsArchived == true;
                transferViewModel.CounterpartAmount = destination?.Amount;
                result.Add(transferViewModel);
            }

            return result.OrderByDescending(transaction => transaction.DateCreated).ToArray();
        }

        private IEnumerable<TransactionAccountViewModel> BuildFilterAccounts(
            IEnumerable<TransactionAccountDto> activeAccounts, Services.Models.Account.AccountDto? selectedAccount)
        {
            List<TransactionAccountViewModel> options = mapper
                .Map<List<TransactionAccountViewModel>>(activeAccounts);

            // An archived account isn't in the active list; keep it selectable while it's the filter.
            if (selectedAccount != null && options.All(option => option.Id != selectedAccount.Id))
            {
                options.Add(new TransactionAccountViewModel
                {
                    Id = selectedAccount.Id,
                    Name = $"{selectedAccount.Name} (archived)",
                    Balance = selectedAccount.Balance
                });
            }

            return options;
        }

        private static string TransferAccountLabel(TransactionDto? leg)
        {
            if (leg == null)
            {
                return "Deleted account";
            }

            return leg.AccountIsArchived ? $"{leg.AccountName} (archived)" : leg.AccountName;
        }

        private static CreateTransferDto CreateTransferDtoFrom(TransferFormViewModel model, decimal exchangeRate)
        {
            return new CreateTransferDto
            {
                SourceAccountId = model.SourceAccountId,
                DestinationAccountId = model.DestinationAccountId,
                Amount = model.Amount,
                ExchangeRate = exchangeRate,
                DateCreated = model.DateCreated,
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim()
            };
        }

        private string GetTransferRedirectUrl(string returnTo, DateTime dateCreated)
        {
            if (NormalizeTransferReturnTo(returnTo) == "Accounts")
            {
                return Url.Action("Index", "Account")!;
            }

            int dayOffset = (dateCreated.Date - userClock.Today).Days;
            return Url.Action(nameof(Index), new { period = "Today", offset = dayOffset })!;
        }

        private static string NormalizeTransferReturnTo(string returnTo)
        {
            return string.Equals(returnTo, "Accounts", StringComparison.OrdinalIgnoreCase)
                ? "Accounts"
                : "Transactions";
        }

        private void AddTransactionValidationErrors(TransactionFormViewModel model)
        {
            if (model.TransactionType is not (TransactionType.Income or TransactionType.Outcome))
            {
                ModelState.AddModelError(nameof(model.TransactionType), "Select income or expense.");
            }

            if (model.AccountId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(model.AccountId), "Select an account.");
            }

            if (model.CategoryId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Select a category.");
            }
        }

        private static CreateTransactionDto CreateTransactionDtoFrom(TransactionFormViewModel model)
        {
            decimal amount = Math.Abs(model.Amount);
            return new CreateTransactionDto
            {
                TransactionType = model.TransactionType,
                Amount = model.TransactionType == TransactionType.Income ? amount : -amount,
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
                DateCreated = model.DateCreated,
                AccountId = model.AccountId,
                CategoryId = model.CategoryId
            };
        }

        private static (DateTime From, DateTime To, string Label) GetPeriodRange(string period, DateTime today, int offset)
        {
            DateTime from;
            DateTime to;
            string label;

            switch (period)
            {
                case "This Week":
                    int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
                    from = today.AddDays(-daysSinceMonday).AddDays(offset * 7);
                    to = from.AddDays(7);
                    label = from.Year == to.AddDays(-1).Year
                        ? $"{from:MMM d} – {to.AddDays(-1):MMM d, yyyy}"
                        : $"{from:MMM d, yyyy} – {to.AddDays(-1):MMM d, yyyy}";
                    break;
                case "This Month":
                    from = new DateTime(today.Year, today.Month, 1).AddMonths(offset);
                    to = from.AddMonths(1);
                    label = from.ToString("MMMM yyyy");
                    break;
                case "This Year":
                    from = new DateTime(today.Year, 1, 1).AddYears(offset);
                    to = from.AddYears(1);
                    label = from.ToString("yyyy");
                    break;
                case AllTimePeriod:
                    from = DateTime.MinValue;
                    to = DateTime.MaxValue;
                    label = "All time";
                    break;
                default:
                    from = today.AddDays(offset);
                    to = from.AddDays(1);
                    label = from.ToString("dddd, MMMM d, yyyy");
                    break;
            }

            return (from, to, label);
        }
    }
}
