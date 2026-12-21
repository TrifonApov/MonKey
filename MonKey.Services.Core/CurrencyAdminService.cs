namespace MonKey.Services.Core
{
    using Contracts;
    using Data.Models;
    using Data.Repository.Contracts;
    using GCommon.Exceptions;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Models.Currency;
    using static GCommon.OutputMessages.Currency;

    public class CurrencyAdminService : ICurrencyAdminService
    {
        private readonly ICurrencyRepository currencyRepository;
        private readonly ILogger<CurrencyAdminService> logger;

        public CurrencyAdminService(ICurrencyRepository currencyRepository, ILogger<CurrencyAdminService> logger)
        {
            this.currencyRepository = currencyRepository;
            this.logger = logger;
        }

        public async Task<IReadOnlyList<AdminCurrencyDto>> GetCurrenciesAsync()
        {
            IReadOnlyList<(Currency Currency, bool IsInUse)> currencies = await currencyRepository
                .GetAllWithUsageAsync();

            return currencies
                .Select(item => new AdminCurrencyDto
                {
                    Id = item.Currency.Id,
                    Name = item.Currency.Name,
                    Code = item.Currency.Code,
                    IsInUse = item.IsInUse
                })
                .ToArray();
        }

        public Task<bool> IsCodeTakenAsync(string code)
        {
            return currencyRepository.CodeExistsAsync(NormalizeCode(code));
        }

        public Task<bool> IsNameTakenAsync(string name, Guid? excludedCurrencyId = null)
        {
            return currencyRepository.NameExistsAsync(name.Trim(), excludedCurrencyId);
        }

        public async Task CreateCurrencyAsync(Guid adminId, string name, string code)
        {
            Currency currency = new()
            {
                Name = name.Trim(),
                Code = NormalizeCode(code)
            };

            try
            {
                await currencyRepository.CreateAsync(currency);
            }
            catch (DbUpdateException ex)
            {
                // e.g. the unique Code index when two requests race past the code check
                logger.LogError(ex, "Admin {AdminId} could not add currency {CurrencyCode}.", adminId, currency.Code);
                throw new EntityPersistFailureException(CreateCurrencyFailureMessage, ex);
            }

            logger.LogWarning("Admin {AdminId} added currency {CurrencyCode} ({CurrencyId}).",
                adminId, currency.Code, currency.Id);
        }

        public async Task RenameCurrencyAsync(Guid adminId, Guid currencyId, string name)
        {
            bool found;
            try
            {
                found = await currencyRepository.RenameAsync(currencyId, name.Trim());
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(ex, "Admin {AdminId} could not rename currency {CurrencyId}.", adminId, currencyId);
                throw new EntityPersistFailureException(RenameCurrencyFailureMessage, ex);
            }

            if (!found)
            {
                throw new EntityNotFoundException(CurrencyNotFoundMessage);
            }

            logger.LogWarning("Admin {AdminId} renamed currency {CurrencyId}.", adminId, currencyId);
        }

        public async Task<string> DeleteCurrencyAsync(Guid adminId, Guid currencyId)
        {
            Currency currency = await currencyRepository.GetByIdAsync(currencyId)
                ?? throw new EntityNotFoundException(CurrencyNotFoundMessage);

            if (await currencyRepository.IsInUseAsync(currencyId))
            {
                throw new CurrencyInUseException();
            }

            bool found;
            try
            {
                found = await currencyRepository.DeleteAsync(currencyId);
            }
            catch (DbUpdateException ex)
            {
                // e.g. the Restrict FK when an account with this currency was created a moment ago
                logger.LogError(ex, "Admin {AdminId} could not delete currency {CurrencyId}.", adminId, currencyId);
                throw new EntityPersistFailureException(DeleteCurrencyFailureMessage, ex);
            }

            if (!found)
            {
                throw new EntityNotFoundException(CurrencyNotFoundMessage);
            }

            logger.LogWarning("Admin {AdminId} deleted currency {CurrencyCode} ({CurrencyId}).",
                adminId, currency.Code, currencyId);
            return currency.Code;
        }

        private static string NormalizeCode(string code)
        {
            return code.Trim().ToUpperInvariant();
        }
    }
}
