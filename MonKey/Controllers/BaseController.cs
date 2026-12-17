namespace MonKey.Controllers
{
    using System.Security.Claims;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using static GCommon.OutputMessages.User;

    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class BaseController : Controller
    {
        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        protected Guid GetUserGuid()
        {
            Guid userGuid = Guid.Parse(GetUserId() 
                                       ?? throw new InvalidOperationException(AuthenticationUserHasNoIdentifierMessage));

            return userGuid;
        }

        /// <summary>
        /// 400 response in the shape the modal forms' JS expects:
        /// { errors: { "FieldName": ["message", ...], "": ["form-level message"] } }
        /// </summary>
        protected BadRequestObjectResult BadRequestWithModelErrors()
        {
            return BadRequest(new
            {
                errors = ModelState
                    .Where(entry => entry.Value?.Errors.Count > 0)
                    .ToDictionary(
                        entry => entry.Key,
                        entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray()),
            });
        }
    }
}
