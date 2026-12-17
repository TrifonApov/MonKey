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
            IEnumerable<TransactionDto> transactions = await transactionService
                .GetUserTransactionsAsync(userId, DateTime.MinValue, DateTime.MaxValue);

            foreach (IGrouping<Guid, TransactionDto> transferGroup in transactions
                .Where(transaction => transaction.TransferId.HasValue)
                .GroupBy(transaction => transaction.TransferId!.Value))
            {
                TransactionDto? source = transferGroup.FirstOrDefault(transaction => transaction.Amount < 0);
                TransactionDto? destination = transferGroup.FirstOrDefault(transaction => transaction.Amount > 0);

                foreach (TransactionDto transferLeg in transferGroup)
                {
                    AccountViewModel? account = accountViewModels.FirstOrDefault(item => item.Id == transferLeg.AccountId);
                    if (account == null)
                    {
                        continue;
                    }

                    bool isOutgoing = transferLeg.Amount < 0;
                    string otherAccount = isOutgoing
                        ? destination?.AccountName ?? "Deleted account"
                        : source?.AccountName ?? "Deleted account";
                    account.Transfers = account.Transfers.Append(new AccountTransferViewModel
                    {
                        TransferId = transferGroup.Key,
                        IsEditable = source != null && destination != null,
                        Description = isOutgoing ? $"Transfer to {otherAccount}" : $"Transfer from {otherAccount}",
                        DateCreated = transferLeg.DateCreated,
                        Amount = Math.Abs(transferLeg.Amount),
                        CurrencyCode = transferLeg.CurrencyCode,
                        IsOutgoing = isOutgoing
                    }).OrderByDescending(item => item.DateCreated).Take(5).ToArray();
                }
            }

            return View(accountViewModels);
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

            if (!string.IsNullOrWhiteSpace(model.Name)
                && await accountService.IsAccountNameTakenAsync(userId, model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), AccountNameTakenMessage);
            }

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

            AccountDto? accountDto = await accountService
                .GetUserAccountByIdAsync(GetUserGuid(), accountId);

            if (accountDto == null)
            {
                return NotFound();
            }

            AccountFormViewModel accountViewModel = mapper
                .Map<AccountFormViewModel>(accountDto);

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

            if (!string.IsNullOrWhiteSpace(model.Name)
                && await accountService.IsAccountNameTakenAsync(userId, model.Name, excludedAccountId: accountId))
            {
                ModelState.AddModelError(nameof(model.Name), AccountNameTakenMessage);
            }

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

            return RedirectToAction(nameof(Index));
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
