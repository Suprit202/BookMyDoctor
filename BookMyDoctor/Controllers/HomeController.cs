using BookMyDoctor.Models;
using Microsoft.AspNetCore.Mvc;
using BookMyDoctor.UI.Controllers.ControllerBase;
using System.Diagnostics;

namespace BookMyDoctor.Controllers
{
    public class HomeController : AppControllerBase
    {
        public IActionResult Index()
        {
            try
            {
                return View();
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }
    }
}
