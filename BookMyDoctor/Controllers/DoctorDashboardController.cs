using AutoMapper;
using BookMyDoctor.Filters;
using BookMyDoctor.Models;
using BookMyDoctor.Service.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BookMyDoctor.UI.Controllers.ControllerBase; 
using System;
using BookMyDoctor.Service.Enum;

namespace BookMyDoctor.Controllers
{
    [TypeFilter(typeof(RoleAuthorizeFilter), Arguments = new object[] { "Doctor" })]
    public class DoctorDashboardController : AppControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IDoctorService _doctorService;
        private readonly IMapper _mapper;

        public DoctorDashboardController(IAppointmentService appointmentService, IDoctorService doctorService, IMapper mapper)
        {
            _appointmentService = appointmentService;
            _doctorService = doctorService;
            _mapper = mapper;
        }


        public async Task<IActionResult> Index(string? searchTerm, string? statusFilter, DateOnly? dateFilter, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId)) return RedirectToAction("Login", "Account");

                if (dateFilter == null && !Request.Query.ContainsKey("dateFilter"))
                {
                    dateFilter = DateOnly.FromDateTime(DateTime.Today);
                }

                var doctor = await _doctorService.GetDoctorByUserIdAsync(userId);

                if (doctor != null)
                {
                    await _appointmentService.AutoCancelPastAppointmentsAsync(doctor.Id);

                    ViewBag.DoctorName = doctor.DoctorName;
                    var stats = await _appointmentService.GetDoctorDailyStatsAsync(doctor.Id);
                    ViewBag.TotalToday = stats.TotalToday;
                    ViewBag.CompletedToday = stats.CompletedToday;
                    ViewBag.PendingToday = stats.PendingToday;
                }
                else
                {
                    ViewBag.DoctorName = "Doctor";
                    ViewBag.TotalToday = 0;
                    ViewBag.CompletedToday = 0;
                    ViewBag.PendingToday = 0;
                }

                var pagedDto = await _appointmentService.GetDoctorAppointmentsAsync(userId, searchTerm, statusFilter, dateFilter, pageNumber, pageSize);

                ViewBag.SearchTerm = searchTerm;
                ViewBag.CurrentStatus = statusFilter;
                ViewBag.CurrentDate = dateFilter?.ToString("yyyy-MM-dd");

                return View(pagedDto);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpPost]
        public async Task<IActionResult> CancelAppointment(int appointmentId)
        {
            try
            {
                var success = await _appointmentService.UpdateAppointmentStatusAsync(appointmentId, "Cancelled");

                if (!success)
                {
                    TempData["ErrorMessage"] = "Could not cancel the appointment.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Appointment cancelled successfully.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsClosed(int appointmentId)
        {
            try
            {
                var success = await _appointmentService.UpdateAppointmentStatusAsync(appointmentId, AppointmentStatus.Closed.ToString());

                if (!success)
                {
                    TempData["ErrorMessage"] = "Could not mark the appointment as closed.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Appointment successfully marked as closed.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ReopenAppointment(int appointmentId)
        {
            try
            {
                var success = await _appointmentService.UpdateAppointmentStatusAsync(appointmentId, AppointmentStatus.Open.ToString());

                if (!success)
                {
                    TempData["ErrorMessage"] = "Could not reopen the appointment.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Appointment successfully reopened.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }
    }
}