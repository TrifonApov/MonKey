namespace MonKey.Controllers
{
    using AutoMapper;
    using Microsoft.AspNetCore.Mvc;
    using MonKey.GCommon.Exceptions;
    using Services.Core.Contracts;
    using Services.Models.Account;
    using Services.Models.Currency;
    using Services.Models.Transaction;
    using Web.ViewModels.Account;
    using Web.ViewModels.Currency;
    using static GCommon.OutputMessages.Account;

    public class AccountController : BaseController
    {
        public const string AccountErrorTempDataKey = "AccountError";

        private const int RecentActivityCount = 5;

        private readonly IAccountService accountService;
        private readonly ITransactionService transactionService;
        private readonly IMapper mapper;

        public AccountController(IAccountService accountService, ITransactionService transactionService, IMapper mapper)
        {
            this.accountService = accountService;
            this.transactionService = transactionService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            Guid userId = GetUserGuid();

            IEnumerable<AccountDto> accounts = await accountService
                .GetAllUserAccountsOrderByNameAsync(userId);

            List<AccountViewModel> accountViewModels = mapper
                .Map<List<AccountViewModel>>(accounts);
            TransactionDto[] transactions = (await transactionService
                .GetUserTransactionsAsync(userId, DateTime.MinValue, DateTime.MaxValue)).ToArray();

            // Both legs of each transfer, to name the other account ("Transfer to Savings").
            Dictionary<Guid, TransactionDto[]> transferLegs = transactions
                .Where(transaction => transaction.TransferId.HasValue)
                .GroupBy(transaction => transaction.TransferId!.Value)
                .ToDictionary(group => group.Key, group => group.ToArray());

            ILookup<Guid, TransactionDto> transactionsByAccount = transactions
                .ToLookup(transaction => transaction.AccountId);

            foreach (AccountViewModel account in accountViewModels)
            {
                account.RecentActivity = transactionsByAccount[account.Id]
                    .OrderByDescending(transaction => transaction.DateCreated)
                    .Take(RecentActivityCount)
                    .Select(transaction => CreateActivity(transaction, transferLegs))
                    .ToArray();
            }

            IEnumerable<AccountDto> archivedAccounts = await accountService
                .GetArchivedUserAccountsAsync(userId);

            AccountIndexViewModel model = new()
            {
                Accounts = accountViewModels,
                ArchivedAccounts = mapper.Map<List<AccountViewModel>>(archivedAccounts)
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            IEnumerable<CurrencyViewModel> currencies = await GetAllCurrenciesAsync();

            return Json(currencies);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AccountFormViewModel model)
        {
            Guid userId = GetUserGuid();

            if (model.CurrencyId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(model.CurrencyId), SelectCurrencyMessage);
            }
            else if (!await accountService.CurrencyExistsAsync(model.CurrencyId))
            {
                ModelState.AddModelError(nameof(model.CurrencyId), CurrencyNotAvailableMessage);
            }

            await AddNameTakenErrorAsync(userId, model.Name);

            if (!ModelState.IsValid)
            {
                return BadRequestWithModelErrors();
            }

            try
            {
                CreateAccountDto accountDto = mapper
                    .Map<CreateAccountDto>(model);

                accountDto.OwnerId = userId;

                await accountService.CreateAccountAsync(accountDto);
            }
            catch (EntityPersistFailureException)
            {
                ModelState.AddModelError(string.Empty, CreateAccountFailureMessage);
                return BadRequestWithModelErrors();
            }

            return Ok(new { redirectUrl = Url.Action(nameof(Index)) });
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid accountId)
        {     
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();

            AccountDto? accountDto = await accountService
                .GetUserAccountByIdAsync(userId, accountId);

            if (accountDto == null)
            {
                return NotFound();
            }

            AccountDetailsViewModel accountViewModel = mapper
                .Map<AccountDetailsViewModel>(accountDto);
            accountViewModel.TransferCount = await accountService
                .GetTransferCountAsync(userId, accountId);
            accountViewModel.TransactionCount = await accountService
                .GetTransactionCountAsync(userId, accountId);

            return View(accountViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid accountId)
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            AccountDto? accountDto = await accountService
                .GetUserAccountByIdAsync(GetUserGuid(), accountId);

            if (accountDto == null)
            {
                return NotFound();
            }

            if (accountDto.IsArchived)
            {
                // Archived accounts are read-only; Details offers Restore.
                return RedirectToAction(nameof(Details), new { accountId });
            }

            AccountEditViewModel accountViewModel = mapper
                .Map<AccountEditViewModel>(accountDto);

            return View(accountViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid accountId, AccountEditViewModel model)
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();

            await AddNameTakenErrorAsync(userId, model.Name, excludedAccountId: accountId);

            if (ModelState.IsValid)
            {
                try
                {
                    UpdateAccountDto accountDto = mapper
                        .Map<UpdateAccountDto>(model);

                    await accountService.UpdateUserAccountAsync(userId, accountId, accountDto);

                    return RedirectToAction(nameof(Details), new { accountId });
                }
                catch (EntityNotFoundException)
                {
                    return NotFound();
                }
                catch (EntityPersistFailureException)
                {
                    ModelState.AddModelError(string.Empty, UpdateAccountFailureMessage);
                }
            }

            // Showing the form again: keep what the user typed, but take the
            // display-only fields from the database, never from the request.
            AccountDto? currentAccount = await accountService
                .GetUserAccountByIdAsync(userId, accountId);

            if (currentAccount == null)
            {
                return NotFound();
            }

            model.Id = currentAccount.Id;
            model.Balance = currentAccount.Balance;
            model.CurrencyCode = currentAccount.CurrencyCode;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> AdjustBalance(Guid accountId)
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            AccountDto? accountDto = await accountService
                .GetUserAccountByIdAsync(GetUserGuid(), accountId);

            if (accountDto == null)
            {
                return NotFound();
            }

            if (accountDto.IsArchived)
            {
                return RedirectToAction(nameof(Details), new { accountId });
            }

            AccountAdjustBalanceViewModel model = mapper
                .Map<AccountAdjustBalanceViewModel>(accountDto);
            model.ActualBalance = accountDto.Balance;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AdjustBalance(Guid accountId, AccountAdjustBalanceViewModel model)
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();

            if (ModelState.IsValid)
            {
                try
                {
                    decimal difference = await accountService
                        .AdjustBalanceAsync(userId, accountId, model.ActualBalance, model.Note);

                    if (difference != 0)
                    {
                        return RedirectToAction(nameof(Details), new { accountId });
                    }

                    ModelState.AddModelError(nameof(model.ActualBalance),
                        string.Format(BalanceAlreadyMatchesMessage, model.ActualBalance.ToString("N2")));
                }
                catch (EntityNotFoundException)
                {
                    return NotFound();
                }
                catch (EntityPersistFailureException)
                {
                    ModelState.AddModelError(string.Empty, AdjustBalanceFailureMessage);
                }
            }

            // Showing the form again: keep what the user typed, reload the rest.
            AccountDto? currentAccount = await accountService
                .GetUserAccountByIdAsync(userId, accountId);

            if (currentAccount == null)
            {
                return NotFound();
            }

            model.Id = currentAccount.Id;
            model.Name = currentAccount.Name;
            model.CurrencyCode = currentAccount.CurrencyCode;
            model.Balance = currentAccount.Balance;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid accountId)
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            try
            {
                await accountService.DeleteUserAccountAsync(GetUserGuid(), accountId);
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
            catch (AccountHasTransfersException ex)
            {
                // Normally prevented by the Details page; this covers a stale page or a crafted POST.
                TempData[AccountErrorTempDataKey] = string.Format(AccountHasTransfersMessage, ex.TransferCount);
                return RedirectToAction(nameof(Details), new { accountId });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Archive(Guid accountId)
        {
            return await SetArchivedAsync(accountId, archive: true);
        }

        [HttpPost]
        public async Task<IActionResult> Restore(Guid accountId)
        {
            return await SetArchivedAsync(accountId, archive: false);
        }

        private async Task<IActionResult> SetArchivedAsync(Guid accountId, bool archive)
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            try
            {
                Guid userId = GetUserGuid();
                if (archive)
                {
                    await accountService.ArchiveUserAccountAsync(userId, accountId);
                }
                else
                {
                    await accountService.RestoreUserAccountAsync(userId, accountId);
                }
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
            catch (EntityPersistFailureException)
            {
                TempData[AccountErrorTempDataKey] = archive ? ArchiveAccountFailureMessage : RestoreAccountFailureMessage;
                return RedirectToAction(nameof(Details), new { accountId });
            }

            return RedirectToAction(nameof(Index));
        }

        private static AccountActivityViewModel CreateActivity(
            TransactionDto transaction, IReadOnlyDictionary<Guid, TransactionDto[]> transferLegs)
        {
            bool isOutgoing = transaction.Amount < 0;
            AccountActivityViewModel activity = new()
            {
                DateCreated = transaction.DateCreated,
                Amount = Math.Abs(transaction.Amount),
                CurrencyCode = transaction.CurrencyCode,
                IsOutgoing = isOutgoing,
                Description = string.IsNullOrWhiteSpace(transaction.Description)
                    ? transaction.CategoryName
                    : transaction.Description
            };

            if (!transaction.TransferId.HasValue)
            {
                return activity;
            }

            TransactionDto[] legs = transferLegs.TryGetValue(transaction.TransferId.Value, out TransactionDto[]? found)
                ? found
                : [transaction];
            TransactionDto? source = legs.FirstOrDefault(leg => leg.Amount < 0);
            TransactionDto? destination = legs.FirstOrDefault(leg => leg.Amount > 0);
            TransactionDto? otherLeg = isOutgoing ? destination : source;

            string otherAccount = otherLeg == null
                ? "Deleted account"
                : otherLeg.AccountIsArchived ? $"{otherLeg.AccountName} (archived)" : otherLeg.AccountName;
            bool involvesArchivedAccount = otherLeg?.AccountIsArchived == true;

            activity.TransferId = transaction.TransferId;
            activity.Description = isOutgoing ? $"Transfer to {otherAccount}" : $"Transfer from {otherAccount}";
            activity.IsEditable = source != null && destination != null && !involvesArchivedAccount;
            activity.IsReadOnly = involvesArchivedAccount;

            return activity;
        }

        /// <summary>
        /// Adds the "name taken" error, with a hint to restore when the name belongs to an archived account.
        /// </summary>
        private async Task AddNameTakenErrorAsync(Guid userId, string? name, Guid? excludedAccountId = null)
        {
            if (string.IsNullOrWhiteSpace(name)
                || !await accountService.IsAccountNameTakenAsync(userId, name, excludedAccountId))
            {
                return;
            }

            bool takenByArchived = await accountService
                .IsAccountNameTakenByArchivedAsync(userId, name, excludedAccountId);

            ModelState.AddModelError(nameof(AccountFormViewModel.Name),
                takenByArchived ? AccountNameTakenByArchivedMessage : AccountNameTakenMessage);
        }

        [HttpGet]
        private async Task<IEnumerable<CurrencyViewModel>> GetAllCurrenciesAsync()
        {
            IEnumerable<CurrencyDto> allCurrencies = await accountService.GetAllCurrenciesAsync();

            IEnumerable<CurrencyViewModel> currencyViewModels = mapper
                .Map<IEnumerable<CurrencyViewModel>>(allCurrencies);

            return currencyViewModels;
        }
    }
}
