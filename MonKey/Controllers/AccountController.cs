namespace MonKey.Controllers
{
    using AutoMapper;
    using GCommon;
    using Microsoft.AspNetCore.Mvc;
    using MonKey.GCommon.Exceptions;
    using Services.Core.Contracts;
    using Services.Models.Account;
    using Services.Models.Currency;
    using Services.Models.Transaction;
    using Web.ViewModels.Account;
    using Web.ViewModels.Currency;
    using static GCommon.OutputMessages.Account;
    using static GCommon.OutputMessages.User;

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
                ModelState.AddModelError(nameof(model.CurrencyId), "Select a currency.");
            }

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
                return ValidationProblem(ModelState);
            }
            //TODO: Catch if the Account name is not unique and give the propper message

            return Ok(new { redirectUrl = Url.Action(nameof(Index)) });
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid accountId)
        {     
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            if (!await accountService.AccountExistsAsync(GetUserGuid(), accountId))
            {
                return NotFound();
            }

            AccountDto? accountDto = await accountService
                .GetAccountDetailsById(accountId);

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
            
            if (!await accountService.AccountExistsAsync(GetUserGuid(), accountId))
            {
                return NotFound();
            }

            AccountDto? accountDto = await accountService.GetAccountDetailsById(accountId);

            if (accountDto == null)
            {
                return NotFound();
            }

            AccountFormViewModel accountViewModel = mapper
                .Map<AccountFormViewModel>(accountDto);

            return View(accountViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid accountId, AccountFormViewModel model)
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            if (!await accountService.AccountExistsAsync(GetUserGuid(), accountId))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                CreateAccountDto accountDto = mapper
                    .Map<CreateAccountDto>(model);

                accountDto.OwnerId = (Guid)GetUserGuid()!;

                await accountService.UpdateAccountAsync(accountId, accountDto);
            }
            catch (EntityPersistFailureException)
            {
                ModelState.AddModelError(string.Empty, UpdateAccountFailureMessage);
                return View(model);
            }
            catch (EntityNotFoundException enfe)
            {
                ModelState.AddModelError(string.Empty, enfe.Message);
                return View(model);
            }

            return RedirectToAction(nameof(Details), new { accountId = accountId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid accountId)
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest();
            }

            if (!await accountService.AccountExistsAsync(GetUserGuid(), accountId))
            {
                return NotFound();
            }

            try
            {
                await accountService.DeleteAccountAsync(accountId);
            }

            catch (EntityPersistFailureException)
            {
                ModelState.AddModelError(string.Empty, UpdateAccountFailureMessage);
                return View(nameof(Index));
            }
            catch (EntityNotFoundException enfe)
            {
                ModelState.AddModelError(string.Empty, enfe.Message);
                return View(nameof(Index));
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
