namespace MonKey.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using System.Diagnostics;
    
    using MonKey.Web.ViewModels;

    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Transaction");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // No [HttpGet]: status code pages re-execute the original request, so a
        // failed POST (e.g. Delete) arrives here as a POST.
        [Route("Home/Error/{statusCode:int?}")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode)
        {
            int code = statusCode ?? StatusCodes.Status500InternalServerError;

            (string title, string message) = code switch
            {
                StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden => (
                    "You don't have access to this page",
                    "If you think this is a mistake, try logging out and back in."),
                StatusCodes.Status404NotFound => (
                    "We couldn't find that page",
                    "It may have been moved or deleted, or the link might be wrong."),
                StatusCodes.Status429TooManyRequests => (
                    "Too many attempts",
                    "For your security, please wait a few minutes and then try again."),
                >= 400 and < 500 => (
                    "That request didn't look right",
                    "The link may be broken or incomplete. Please go back and try again."),
                _ => (
                    "Something went wrong on our side",
                    "Sorry about that. Please try again in a moment."),
            };

            Response.StatusCode = code;

            return View(new ErrorViewModel
            {
                StatusCode = code,
                Title = title,
                Message = message,
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            });
        }
    }
}
