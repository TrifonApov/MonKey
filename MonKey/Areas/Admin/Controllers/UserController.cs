namespace MonKey.Areas.Admin.Controllers
{
    using GCommon.Exceptions;
    using Microsoft.AspNetCore.Mvc;
    using Services.Common;
    using Services.Core.Contracts;
    using Services.Models.User;
    using Web.ViewModels.Admin;
    using static GCommon.OutputMessages.User;

    public class UserController : AdminController
    {
        private const int PageSize = 25;
        private const int MaxPageNumber = 1_000_000;

        private readonly IUserAdminService userAdminService;
        private readonly IUserClock userClock;

        public UserController(IUserAdminService userAdminService, IUserClock userClock)
        {
            this.userAdminService = userAdminService;
            this.userClock = userClock;
        }

        // "pageNumber", not "page": that name is reserved by ASP.NET routing.
        [HttpGet]
        public async Task<IActionResult> Index(string? search = null, int pageNumber = 1)
        {
            pageNumber = Math.Clamp(pageNumber, 1, MaxPageNumber);

            (IReadOnlyList<AdminUserDto> users, int totalCount) = await userAdminService
                .SearchUsersAsync(search, pageNumber, PageSize);

            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
            if (pageNumber > totalPages)
            {
                return RedirectToAction(nameof(Index), new { search, pageNumber = totalPages });
            }

            return View(new UserListViewModel
            {
                Search = search,
                PageNumber = pageNumber,
                TotalPages = totalPages,
                TotalCount = totalCount,
                Users = users.Select(user => new UserListItemViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    IsAdmin = user.IsAdmin,
                    LockedOn = user.LockedByAdminOn.HasValue
                        ? TimeZoneInfo.ConvertTime(user.LockedByAdminOn.Value, userClock.TimeZone).DateTime
                        : null,
                    IsTemporarilyLocked = user.IsTemporarilyLocked
                }).ToArray()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Lock(Guid userId, string? search = null, int pageNumber = 1)
        {
            return await ChangeLockAsync(
                () => userAdminService.LockUserAsync(GetUserGuid(), userId), UserLockedMessage, search, pageNumber);
        }

        [HttpPost]
        public async Task<IActionResult> Unlock(Guid userId, string? search = null, int pageNumber = 1)
        {
            return await ChangeLockAsync(
                () => userAdminService.UnlockUserAsync(GetUserGuid(), userId), UserUnlockedMessage, search, pageNumber);
        }

        private async Task<IActionResult> ChangeLockAsync(
            Func<Task<string>> change, string successMessage, string? search, int pageNumber)
        {
            try
            {
                string email = await change();
                TempData[UserStatusTempDataKey] = string.Format(successMessage, email);
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
            catch (AdminCannotBeLockedException)
            {
                TempData[UserErrorTempDataKey] = AdminCannotBeLockedMessage;
            }
            catch (EntityPersistFailureException ex)
            {
                TempData[UserErrorTempDataKey] = ex.Message;
            }

            return RedirectToAction(nameof(Index), new { search, pageNumber });
        }
    }
}
