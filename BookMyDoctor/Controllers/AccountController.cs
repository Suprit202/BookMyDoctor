using BookMyDoctor.Models;
using BookMyDoctor.Service.Services;
using BookMyDoctor.UI.Controllers;
using BookMyDoctor.UI.Controllers.ControllerBase;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BookMyDoctor.Controllers
{
    public class AccountController : AppControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            try
            {
                return View();
            }
            catch (Exception error) { 
                HandleError(error);
                return ServerError();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            try
            {
                if (!ModelState.IsValid) return View(model);

                var user = await _accountService.Login(model.Email, model.Password);

                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid email or password.");
                    return View(model);
                }

                string userRole = await _accountService.GetUserRoleName(user.Id);

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim(ClaimTypes.Role, userRole)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                if (userRole == "Admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                else if (userRole == "Doctor")
                {
                    return RedirectToAction("Index", "DoctorDashboard");
                }

                return RedirectToAction("Index", "DoctorDashboard");
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("Login");
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }
    }
}