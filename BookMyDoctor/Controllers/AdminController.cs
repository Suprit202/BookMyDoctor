using AutoMapper;
using BookMyDoctor.Filters;
using BookMyDoctor.Service.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using BookMyDoctor.UI.Controllers.ControllerBase; 
using System;

namespace BookMyDoctor.Controllers
{
    [TypeFilter(typeof(RoleAuthorizeFilter), Arguments = new object[] { "Admin" })]
    public class AdminController : AppControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IMapper _mapper;

        public AdminController(IAppointmentService appointmentService, IMapper mapper)
        {
            _appointmentService = appointmentService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Dashboard(string? searchTerm, string? statusFilter, DateOnly? dateFilter, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var pagedDto = await _appointmentService.GetAdminAppointmentsAsync(searchTerm, statusFilter, dateFilter, pageNumber, pageSize);

                ViewBag.SearchTerm = searchTerm;
                ViewBag.CurrentStatus = statusFilter;
                ViewBag.CurrentDate = dateFilter?.ToString("yyyy-MM-dd");

                return View(pagedDto);
            }
            catch (Exception)
            {
                ServerError();
                throw;
            }
        }
    }
}
