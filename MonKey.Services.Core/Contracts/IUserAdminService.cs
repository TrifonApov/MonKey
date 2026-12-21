namespace MonKey.Services.Core.Contracts
{
    using Models.User;

    public interface IUserAdminService
    {
        Task<(IReadOnlyList<AdminUserDto> Users, int TotalCount)> SearchUsersAsync(string? email, int pageNumber, int pageSize);

        /// <summary>Checked in the database, so a removed role stops working immediately.</summary>
        Task<AdminAccess> GetAdminAccessAsync(Guid userId);

        /// <summary>Locks the user until an admin unlocks them. Returns their email.</summary>
        Task<string> LockUserAsync(Guid adminId, Guid userId);

        /// <summary>Removes any lock, also one from too many wrong passwords. Returns the user's email.</summary>
        Task<string> UnlockUserAsync(Guid adminId, Guid userId);
    }
}
