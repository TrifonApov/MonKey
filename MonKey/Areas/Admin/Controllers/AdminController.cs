namespace MonKey.Areas.Admin.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using MonKey.Controllers;
    using static GCommon.ApplicationConstants;

    /// <summary>
    /// Base for all admin pages. UseHiddenAdminArea already answers 404 for everyone else;
    /// the role is required here as well, in case that middleware is ever moved or removed.
    /// </summary>
    [Area(AdminAreaName)]
    [Authorize(Roles = AdminRoleName)]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public abstract class AdminController : BaseController
    {
    }
}
