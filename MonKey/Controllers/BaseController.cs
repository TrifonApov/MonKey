namespace MonKey.Controllers
{
    using System.Security.Claims;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class BaseController : Controller
    {
        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        protected Guid? GetUserGuid()
        {
            Guid userGuid = Guid.Parse(GetUserId() 
                                       ?? throw new InvalidOperationException("The authenticated user has no identifier."));

            return userGuid;
        }
    }
}
