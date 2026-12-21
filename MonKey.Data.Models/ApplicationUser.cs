namespace MonKey.Data.Models
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;

    public class ApplicationUser : IdentityUser<Guid>
    {
        [Comment("User's Birthdate")]
        public DateOnly Birthdate { get; set; }

        // Set only when an admin locks the account. Too many wrong passwords also lock it for a
        // few minutes, but that uses only Identity's LockoutEnd.
        [Comment("When an admin locked the user (null = not locked by an admin)")]
        public DateTimeOffset? LockedByAdminOn { get; set; }

        [Comment("All user's accounts")]
        public ICollection<Account> Accounts { get; set; }
            = new HashSet<Account>();
    }
}
