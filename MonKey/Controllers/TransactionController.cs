namespace MonKey.Controllers
{
    using AutoMapper;
    using Microsoft.AspNetCore.Mvc;
    using MonKey.Data.Models;
    using MonKey.GCommon;
    using MonKey.Services.Core.Contracts;
    using MonKey.Services.Models.Transaction;
    using MonKey.Web.ViewModels.Transaction;
    using static GCommon.ApplicationConstants;

    public class TransactionController : BaseController
    {
        private readonly ITransactionService transactionService;
        private readonly IMapper mapper;

        public TransactionController(ITransactionService transactionService, IMapper mapper)
        {
            this.transactionService = transactionService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? period = "Today", int offset = 0)
        {
            if (offset is < -TransactionPeriodOffsetLimit or > TransactionPeriodOffsetLimit)
            {
                return BadRequest();
            }

            string selectedPeriod = TransactionPeriods.FirstOrDefault(value =>
                string.Equals(value, period, StringComparison.OrdinalIgnoreCase)) ?? "Today";
            DateTime today = DateTime.Today;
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

            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");

            IEnumerable<TransactionDto> transactions = await transactionService
                .GetUserTransactionsAsync(userId, from, to);
            IEnumerable<TransactionViewModel> transactionViewModels = CreateTransactionViewModels(transactions);
            IEnumerable<TransactionAccountDto> accounts = await transactionService.GetUserAccountsAsync(userId);
            IEnumerable<TransactionAccountDto> eurAccounts = accounts
                .Where(account => string.Equals(account.CurrencyCode, "EUR", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            TransactionIndexViewModel model = new()
            {
                Period = selectedPeriod,
                Offset = offset,
                PeriodLabel = label,
                EurAccounts = mapper.Map<IEnumerable<TransactionAccountViewModel>>(eurAccounts),
                EurTotalBalance = eurAccounts.Sum(account => account.Balance),
                Transactions = transactionViewModels
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Transfer(Guid? sourceAccountId = null, string returnTo = "Transactions")
        {
            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");
            IEnumerable<TransactionAccountDto> accounts = await transactionService.GetUserAccountsAsync(userId);
            return Json(new { accounts, sourceAccountId, returnTo });
        }

        [HttpPost]
        public async Task<IActionResult> Transfer(TransferFormViewModel model)
        {
            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");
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

            bool created = await transactionService.CreateTransferAsync(userId, CreateTransferDtoFrom(model, exchangeRate));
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

            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");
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

            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");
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

            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");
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
            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");

            IEnumerable<TransactionAccountDto> accounts = await transactionService
                .GetUserAccountsAsync(userId);
            IEnumerable<TransactionCategoryDto> categories = await transactionService
                .GetCategoriesAsync();

            return Json(new { accounts, categories });
        }

        [HttpPost]
        public async Task<IActionResult> Create(TransactionFormViewModel model)
        {
            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");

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

            int dayOffset = (model.DateCreated.Date - DateTime.Today).Days;
            return Ok(new { redirectUrl = Url.Action(nameof(Index), new { period = "Today", offset = dayOffset }) });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid transactionId)
        {
            if (transactionId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");
           
            TransactionDto? transaction = await transactionService
                .GetUserTransactionAsync(userId, transactionId);

            if (transaction == null)
            {
                return NotFound();
            }

            if (transaction.TransferId.HasValue)
            {
                return BadRequest();
            }

            IEnumerable<TransactionAccountDto> accounts = await transactionService
                .GetUserAccountsAsync(userId);

            IEnumerable<TransactionCategoryDto> categories = await transactionService
                .GetCategoriesAsync();

            return Json(new { accounts, categories, transaction });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid transactionId, TransactionFormViewModel model)
        {
            if (transactionId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");
            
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

            int dayOffset = (model.DateCreated.Date - DateTime.Today).Days;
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
            
            Guid userId = GetUserGuid()
                          ?? throw new InvalidOperationException("The authenticated user has no identifier.");
            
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
                transferViewModel.IsOutgoingTransfer = primaryLeg.Amount < 0;
                transferViewModel.CounterpartAccountName = destination?.AccountName ?? (source == null ? "Deleted account" : "Deleted account");
                transferViewModel.CounterpartAmount = destination?.Amount;
                transferViewModel.CounterpartCurrencyCode = destination?.CurrencyCode;
                result.Add(transferViewModel);
            }

            return result.OrderByDescending(transaction => transaction.DateCreated).ToArray();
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

            int dayOffset = (dateCreated.Date - DateTime.Today).Days;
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
                ModelState.AddModelError(nameof(model.TransactionType), "Select income or outcome.");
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
