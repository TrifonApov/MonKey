namespace MonKey.Areas.Admin.Controllers
{
    using GCommon.Exceptions;
    using Microsoft.AspNetCore.Mvc;
    using Services.Core.Contracts;
    using Services.Models.Currency;
    using Web.ViewModels.Admin;
    using static Data.Common.EntityValidation.Currency;
    using static GCommon.OutputMessages.Currency;

    public class CurrencyController : AdminController
    {
        private readonly ICurrencyAdminService currencyAdminService;

        public CurrencyController(ICurrencyAdminService currencyAdminService)
        {
            this.currencyAdminService = currencyAdminService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return await ListAsync(new AddCurrencyViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Add(
            [Bind(Prefix = nameof(CurrencyListViewModel.NewCurrency))] AddCurrencyViewModel model)
        {
            const string nameKey = $"{nameof(CurrencyListViewModel.NewCurrency)}.{nameof(AddCurrencyViewModel.Name)}";
            const string codeKey = $"{nameof(CurrencyListViewModel.NewCurrency)}.{nameof(AddCurrencyViewModel.Code)}";

            if (ModelState.IsValid)
            {
                string? nameError = await GetNameErrorAsync(model.Name);
                if (nameError != null)
                {
                    ModelState.AddModelError(nameKey, nameError);
                }

                if (await currencyAdminService.IsCodeTakenAsync(model.Code))
                {
                    ModelState.AddModelError(codeKey, CurrencyCodeTakenMessage);
                }
            }

            if (!ModelState.IsValid)
            {
                return await ListAsync(model);
            }

            try
            {
                await currencyAdminService.CreateCurrencyAsync(GetUserGuid(), model.Name, model.Code);
            }
            catch (EntityPersistFailureException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return await ListAsync(model);
            }

            TempData[CurrencyStatusTempDataKey] = string.Format(CurrencyAddedMessage, model.Code.ToUpperInvariant());
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Rename(Guid currencyId, string? name)
        {
            string? nameError = await GetNameErrorAsync(name, currencyId);
            if (nameError != null)
            {
                TempData[CurrencyErrorTempDataKey] = nameError;
                return RedirectToAction(nameof(Index));
            }

            return await ChangeAsync(async () =>
            {
                await currencyAdminService.RenameCurrencyAsync(GetUserGuid(), currencyId, name!);
                return string.Format(CurrencyRenamedMessage, name!.Trim());
            });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid currencyId)
        {
            return await ChangeAsync(async () => string.Format(
                CurrencyDeletedMessage,
                await currencyAdminService.DeleteCurrencyAsync(GetUserGuid(), currencyId)));
        }

        private async Task<IActionResult> ChangeAsync(Func<Task<string>> change)
        {
            try
            {
                TempData[CurrencyStatusTempDataKey] = await change();
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
            catch (CurrencyInUseException)
            {
                TempData[CurrencyErrorTempDataKey] = CurrencyInUseMessage;
            }
            catch (EntityPersistFailureException ex)
            {
                TempData[CurrencyErrorTempDataKey] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // The length is checked without the spaces around the name, because it's saved without them.
        private async Task<string?> GetNameErrorAsync(string? name, Guid? excludedCurrencyId = null)
        {
            string trimmedName = name?.Trim() ?? string.Empty;

            if (trimmedName.Length is < CurrencyNameMinLength or > CurrencyNameMaxLength)
            {
                return string.Format(CurrencyNameLengthMessage, CurrencyNameMinLength, CurrencyNameMaxLength);
            }

            return await currencyAdminService.IsNameTakenAsync(trimmedName, excludedCurrencyId)
                ? CurrencyNameTakenMessage
                : null;
        }

        private async Task<IActionResult> ListAsync(AddCurrencyViewModel newCurrency)
        {
            IReadOnlyList<AdminCurrencyDto> currencies = await currencyAdminService.GetCurrenciesAsync();

            return View(nameof(Index), new CurrencyListViewModel
            {
                NewCurrency = newCurrency,
                Currencies = currencies.Select(currency => new CurrencyListItemViewModel
                {
                    Id = currency.Id,
                    Name = currency.Name,
                    Code = currency.Code,
                    IsInUse = currency.IsInUse
                }).ToArray()
            });
        }
    }
}
