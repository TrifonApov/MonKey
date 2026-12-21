namespace MonKey.Services.Core
{
    using Contracts;
    using Data.Models;
    using Data.Repository.Contracts;
    using GCommon.Exceptions;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Logging;
    using Models.User;
    using static GCommon.ApplicationConstants;
    using static GCommon.OutputMessages.User;

    public class UserAdminService : IUserAdminService
    {
        private readonly IUserRepository userRepository;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ILogger<UserAdminService> logger;

        public UserAdminService(
            IUserRepository userRepository,
            UserManager<ApplicationUser> userManager,
            ILogger<UserAdminService> logger)
        {
            this.userRepository = userRepository;
            this.userManager = userManager;
            this.logger = logger;
        }

        public async Task<(IReadOnlyList<AdminUserDto> Users, int TotalCount)> SearchUsersAsync(string? email, int pageNumber, int pageSize)
        {
            (IReadOnlyList<ApplicationUser> users, int totalCount) = await userRepository
                .SearchUsersAsync(email?.Trim(), (pageNumber - 1) * pageSize, pageSize);
            IReadOnlySet<Guid> adminIds = await userRepository.GetAdminIdsAsync();
            DateTimeOffset now = DateTimeOffset.UtcNow;

            AdminUserDto[] userDtos = users
                .Select(user => new AdminUserDto
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    IsAdmin = adminIds.Contains(user.Id),
                    LockedByAdminOn = user.LockedByAdminOn,
                    IsTemporarilyLocked = user.LockedByAdminOn == null && user.LockoutEnd > now
                })
                .ToArray();

            return (userDtos, totalCount);
        }

        public async Task<AdminAccess> GetAdminAccessAsync(Guid userId)
        {
            return await userRepository.GetAdminTwoFactorEnabledAsync(userId) switch
            {
                true => AdminAccess.Allowed,
                false => AdminAccess.NeedsTwoFactor,
                null => AdminAccess.None
            };
        }

        public async Task<string> LockUserAsync(Guid adminId, Guid userId)
        {
            ApplicationUser user = await GetUserAsync(userId);

            if (await userManager.IsInRoleAsync(user, AdminRoleName))
            {
                throw new AdminCannotBeLockedException();
            }

            user.LockoutEnabled = true; // off for users registered in Development
            user.LockoutEnd = DateTimeOffset.MaxValue;
            user.LockedByAdminOn ??= DateTimeOffset.UtcNow;

            // Saves the changes above too. The new stamp invalidates the user's sign-in cookies.
            ThrowIfFailed(await userManager.UpdateSecurityStampAsync(user), adminId, userId);
            logger.LogWarning("Admin {AdminId} locked user {TargetUserId}.", adminId, userId);

            return user.Email ?? string.Empty;
        }

        public async Task<string> UnlockUserAsync(Guid adminId, Guid userId)
        {
            ApplicationUser user = await GetUserAsync(userId);

            user.LockoutEnd = null;
            user.LockedByAdminOn = null;
            user.AccessFailedCount = 0;

            ThrowIfFailed(await userManager.UpdateAsync(user), adminId, userId);
            logger.LogWarning("Admin {AdminId} unlocked user {TargetUserId}.", adminId, userId);

            return user.Email ?? string.Empty;
        }

        private async Task<ApplicationUser> GetUserAsync(Guid userId)
        {
            return await userManager.FindByIdAsync(userId.ToString())
                   ?? throw new EntityNotFoundException(UserNotFoundMessage);
        }

        private void ThrowIfFailed(IdentityResult result, Guid adminId, Guid userId)
        {
            if (result.Succeeded)
            {
                return;
            }

            logger.LogError("Admin {AdminId} could not update user {TargetUserId}: {Errors}.",
                adminId, userId, string.Join(", ", result.Errors.Select(error => error.Code)));
            throw new EntityPersistFailureException(UpdateUserFailureMessage);
        }
    }
}
