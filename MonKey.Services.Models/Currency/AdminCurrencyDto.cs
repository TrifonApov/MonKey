namespace MonKey.Services.Models.Currency
{
    public class AdminCurrencyDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Code { get; set; } = null!;

        /// <summary>Whether any account uses it. Admins see only yes or no, never which or how many.</summary>
        public bool IsInUse { get; set; }
    }
}
