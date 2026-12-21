namespace MonKey.Web.ViewModels.Admin
{
    public class UserListItemViewModel
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = null!;

        public bool IsAdmin { get; set; }

        /// <summary>When an admin locked the user, in the viewing admin's time zone.</summary>
        public DateTime? LockedOn { get; set; }

        public bool IsTemporarilyLocked { get; set; }
    }
}
