using Microsoft.AspNetCore.Mvc;

namespace BookMyDoctor.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error/HandleError/{statusCode?}")]
        public IActionResult HandleError(int statusCode)
        {
            switch (statusCode)
            {
                case 403:
                    return View("~/Views/Shared/Error403.cshtml");
                case 404:
                    return View("~/Views/Shared/Error404.cshtml");
                case 500:
                default:
                    return View("~/Views/Shared/Error500.cshtml");
            }
        }
    }
}