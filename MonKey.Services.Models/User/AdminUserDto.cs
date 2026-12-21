namespace MonKey.Services.Models.User
{
    /// <summary>What an admin may see about a user. No financial data, by design.</summary>
    public class AdminUserDto
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = null!;

        public bool IsAdmin { get; set; }

        public DateTimeOffset? LockedByAdminOn { get; set; }

        /// <summary>Locked for a few minutes after too many wrong passwords.</summary>
        public bool IsTemporarilyLocked { get; set; }
    }
}
