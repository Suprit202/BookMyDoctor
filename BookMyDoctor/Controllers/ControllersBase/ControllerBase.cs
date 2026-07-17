using BookMyDoctor.Repository.Repositories.RepositoriesBase;
using BookMyDoctor.Utility.Logger;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Runtime.CompilerServices;

namespace BookMyDoctor.UI.Controllers.ControllerBase
{
    public abstract class AppControllerBase : Controller
    {
        protected void HandleError(
            Exception exception,
            [CallerMemberName] string methodName = "",
            [CallerFilePath] string filePath = "")
        {
            var className = Path.GetFileNameWithoutExtension(filePath);
            ErrorLogger.LogError(exception, "UI", className, methodName);
        }

        protected IActionResult ServerError()
            => RedirectToAction("HandleError", "Error", new { statusCode = 500 });

        protected IActionResult NotFoundError()
            => RedirectToAction("HandleError", "Error", new { statusCode = 404 });

        protected IActionResult AccessDeniedError()
            => RedirectToAction("HandleError", "Error", new { statusCode = 403 });
    }
}
