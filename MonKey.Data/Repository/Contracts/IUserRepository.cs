namespace MonKey.Data.Repository.Contracts
{
    using Models;

    public interface IUserRepository
    {
        /// <summary>One page of users ordered by email, and how many match the search in total.</summary>
        Task<(IReadOnlyList<ApplicationUser> Users, int TotalCount)> SearchUsersAsync(string? email, int skip, int take);

        Task<IReadOnlySet<Guid>> GetAdminIdsAsync();

        /// <summary>
        /// For an admin who isn't locked: whether two-step sign-in is on. Null for everyone else.
        /// </summary>
        Task<bool?> GetAdminTwoFactorEnabledAsync(Guid userId);
    }
}
