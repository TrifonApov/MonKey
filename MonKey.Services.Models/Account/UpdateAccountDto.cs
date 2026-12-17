namespace MonKey.Services.Models.Account
{
    /// <summary>
    /// The only account fields a user may change after creation.
    /// Balance is changed by transactions; currency and owner never change.
    /// </summary>
    public class UpdateAccountDto
    {
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}
