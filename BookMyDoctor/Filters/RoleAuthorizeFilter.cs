using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using BookMyDoctor.Service.Services;

namespace BookMyDoctor.Filters
{
    public class RoleAuthorizeFilter : IAsyncAuthorizationFilter
    {
        private readonly string _requiredRole;
        private readonly IAccountService _accountService;

        public RoleAuthorizeFilter(string requiredRole, IAccountService accountService)
        {
            _requiredRole = requiredRole;
            _accountService = accountService;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            var userIdClaim = context.HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                context.Result = new ForbidResult();
                return;
            }

            var hasRole = await _accountService.VerifyUserRole(userId, _requiredRole);

            if (!hasRole)
            {
                context.Result = new ForbidResult();
            }
        }
    }
}