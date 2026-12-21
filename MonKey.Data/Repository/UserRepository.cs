namespace MonKey.Data.Repository
{
    using Contracts;
    using Microsoft.EntityFrameworkCore;
    using Models;

    public class UserRepository : BaseRepository, IUserRepository
    {
        private const string NormalizedAdminRoleName = "ADMIN";

        public UserRepository(MonkeyDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<(IReadOnlyList<ApplicationUser> Users, int TotalCount)> SearchUsersAsync(string? email, int skip, int take)
        {
            IQueryable<ApplicationUser> query = DbContext.Users.AsNoTracking();

            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(user => user.Email!.Contains(email));
            }

            int totalCount = await query.CountAsync();

            // Only what the admin list shows: password hashes and birthdates are never loaded.
            List<ApplicationUser> users = await query
                .OrderBy(user => user.Email)
                .ThenBy(user => user.Id)
                .Skip(skip)
                .Take(take)
                .Select(user => new ApplicationUser
                {
                    Id = user.Id,
                    Email = user.Email,
                    LockoutEnd = user.LockoutEnd,
                    LockedByAdminOn = user.LockedByAdminOn
                })
                .ToListAsync();

            return (users, totalCount);
        }

        public async Task<IReadOnlySet<Guid>> GetAdminIdsAsync()
        {
            return await AdminIds().ToHashSetAsync();
        }

        public async Task<bool?> GetAdminTwoFactorEnabledAsync(Guid userId)
        {
            IQueryable<Guid> adminIds = AdminIds();

            return await DbContext.Users
                .Where(user => user.Id == userId
                    && user.LockedByAdminOn == null
                    && adminIds.Contains(user.Id))
                .Select(user => (bool?)user.TwoFactorEnabled)
                .FirstOrDefaultAsync();
        }

        private IQueryable<Guid> AdminIds()
        {
            return DbContext.UserRoles
                .Where(userRole => DbContext.Roles
                    .Any(role => role.Id == userRole.RoleId && role.NormalizedName == NormalizedAdminRoleName))
                .Select(userRole => userRole.UserId);
        }
    }
}
