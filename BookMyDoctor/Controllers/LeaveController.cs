using BookMyDoctor.Filters;
using BookMyDoctor.Models;
using BookMyDoctor.Service.Services.IServices;
using BookMyDoctor.UI.Controllers.ControllerBase;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookMyDoctor.Controllers
{
    [TypeFilter(typeof(RoleAuthorizeFilter), Arguments = new object[] { "Doctor" })]
    public class LeaveController : AppControllerBase
    {
        private readonly IDoctorService _doctorService;

        public LeaveController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                int userId = GetCurrentUserId();
                if (userId == 0) return RedirectToAction("Login", "Account");

                var doctor = await _doctorService.GetDoctorByUserIdAsync(userId);
                if (doctor == null) return NotFound("Doctor profile not found.");

                var viewModel = new ManageLeaveViewModel
                {
                    NewLeaveDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                    UpcomingLeaves = await _doctorService.GetUpcomingLeavesAsync(doctor.Id)
                };

                return View(viewModel);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddLeave(ManageLeaveViewModel model)
        {
            try
            {
                int userId = GetCurrentUserId();
                if (userId == 0) return RedirectToAction("Login", "Account");

                var doctor = await _doctorService.GetDoctorByUserIdAsync(userId);
                if (doctor == null) return NotFound();

                if (!ModelState.IsValid)
                {
                    model.UpcomingLeaves = await _doctorService.GetUpcomingLeavesAsync(doctor.Id);
                    return View("Index", model);
                }

                var result = await _doctorService.AddLeaveAsync(doctor.Id, model.NewLeaveDate, userId);

                if (result.Success)
                    TempData["SuccessMessage"] = result.Message;
                else
                    TempData["ErrorMessage"] = result.Message;

                return RedirectToAction("Index");
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpPost]
        public async Task<IActionResult> RemoveLeave(int leaveId)
        {
            try
            {
                int userId = GetCurrentUserId();
                if (userId == 0) return RedirectToAction("Login", "Account");

                var doctor = await _doctorService.GetDoctorByUserIdAsync(userId);
                if (doctor == null) return NotFound();

                var success = await _doctorService.RemoveLeaveAsync(leaveId, doctor.Id, userId);

                if (success)
                    TempData["SuccessMessage"] = "Leave revoked successfully. The date is now open for new bookings.";
                else
                    TempData["ErrorMessage"] = "Failed to revoke leave record.";

                return RedirectToAction("Index");
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [NonAction]
        private int GetCurrentUserId()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            return claim != null && int.TryParse(claim.Value, out int id) ? id : 0;
        }
    }
}