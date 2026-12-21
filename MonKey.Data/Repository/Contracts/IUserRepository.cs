namespace MonKey.Data.Repository.Contracts
{
    using Models;

    public interface IUserRepository
    {
        /// <summary>One page of users ordered by email, and how many match the search in total.</summary>
        Task<(IReadOnlyList<ApplicationUser> Users, int TotalCount)> SearchUsersAsync(string? email, int skip, int take);

        Task<IReadOnlySet<Guid>> GetAdminIdsAsync();

        /// <summary>True if the user has the Admin role right now and isn't locked by an admin.</summary>
        Task<bool> IsActiveAdminAsync(Guid userId);
    }
}
