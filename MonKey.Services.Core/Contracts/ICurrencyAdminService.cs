namespace MonKey.Services.Core.Contracts
{
    using Models.Currency;

    public interface ICurrencyAdminService
    {
        Task<IReadOnlyList<AdminCurrencyDto>> GetCurrenciesAsync();

        Task<bool> IsCodeTakenAsync(string code);

        Task<bool> IsNameTakenAsync(string name, Guid? excludedCurrencyId = null);

        /// <summary>The code is stored in capital letters and never changes afterwards.</summary>
        Task CreateCurrencyAsync(Guid adminId, string name, string code);

        Task RenameCurrencyAsync(Guid adminId, Guid currencyId, string name);

        /// <summary>Only for currencies no account uses. Returns the deleted currency's code.</summary>
        Task<string> DeleteCurrencyAsync(Guid adminId, Guid currencyId);
    }
}
