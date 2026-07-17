using AutoMapper;
using BookMyDoctor.Models;
using BookMyDoctor.Service.DTO;
using BookMyDoctor.Service.DTOs;
using BookMyDoctor.Service.Services.IServices;
using BookMyDoctor.UI.Controllers.ControllerBase;
using BookMyDoctor.Enum;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Threading.Tasks;

namespace BookMyDoctor.Controllers
{
    public class PatientController : AppControllerBase
    {
        private readonly IDoctorService _doctorService;
        private readonly IAppointmentService _appointmentService;
        private readonly IMapper _mapper;   

        public PatientController(IDoctorService doctorService, IAppointmentService appointmentService, IMapper mapper)
        {
            _doctorService = doctorService;
            _appointmentService = appointmentService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? hospitalId, int? departmentId, int? specializationId)
        {
            try
            {
                var doctorDtos = await _doctorService.GetAllActiveDoctorsAsync(hospitalId, departmentId, specializationId);

                var doctorViewModels = doctorDtos.Select(d => new DoctorCardViewModel
                {
                    Id = d.Id,
                    DoctorName = d.DoctorName,
                    DayStartTime = d.DayStartTime,
                    DayEndTime = d.DayEndTime,
                    AppointmentSlotTime = d.AppointmentSlotTime,
                    Departments = d.Departments,
                    Specializations = d.Specializations
                }).ToList();

                var filters = await _doctorService.GetSearchFiltersAsync();

                ViewBag.Hospitals = filters.Hospitals;
                ViewBag.Departments = filters.Departments;
                ViewBag.Specializations = filters.Specializations;
                ViewBag.SelectedHospital = hospitalId;
                ViewBag.SelectedDepartment = departmentId;
                ViewBag.SelectedSpecialization = specializationId;

                return View(doctorViewModels);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpGet]
        public async Task<IActionResult> BookSlot(int doctorId, DateTime? date)
        {
            try
            {
                var selectedDate = date ?? DateTime.Today.AddDays(1);

                var dto = await _doctorService.GetDoctorBookingDetailsAsync(doctorId, selectedDate);

                if (dto == null) return NotFound();

                var viewModel = _mapper.Map<DoctorBookingViewModel>(dto);

                return View(viewModel);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpGet]
        public async Task<IActionResult> PatientDetails(int doctorId, DateTime date, string time)
        {
            try
            {
                ViewBag.CountryCodes = await _appointmentService.GetCountryCodesAsync();

                var viewModel = new BookingRequestViewModel
                {
                    DoctorId = doctorId,
                    AppointmentDate = date,
                    AppointmentTime = time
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
        public async Task<IActionResult> ConfirmBooking(BookingRequestViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.CountryCodes = await _appointmentService.GetCountryCodesAsync();
                    return View("PatientDetails", model);
                }

                var dto = _mapper.Map<BookingRequestDTO>(model);

                string? appointmentCode = await _appointmentService.CreateAppointmentAsync(dto);

                if (string.IsNullOrEmpty(appointmentCode))
                {
                    return RedirectToAction("BookingFailed", new { doctorId = model.DoctorId });
                }

                return RedirectToAction("BookingSuccess", new { code = appointmentCode });
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpGet]
        public IActionResult BookingFailed(int doctorId)
        {
            try
            {
                ViewBag.DoctorId = doctorId;
                return View();
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSlotGrid(int doctorId, DateTime date)
        {
            try
            {
                var dto = await _doctorService.GetDoctorBookingDetailsAsync(doctorId, date);
                if (dto == null) return NotFound();

                var viewModel = _mapper.Map<DoctorBookingViewModel>(dto);
                return PartialView("_SlotGridPartial", viewModel);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpGet]
        public async Task<IActionResult> BookingSuccess(string code)
        {
            try
            {
                if (string.IsNullOrEmpty(code)) return RedirectToAction("Index");

                var receipt = await _appointmentService.GetAppointmentReceiptByCodeAsync(code);
                if (receipt == null) return NotFound();

                return View(receipt);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpGet]
        public async Task<IActionResult> DownloadSlip(string code)
        {
            try
            {
                var receipt = await _appointmentService.GetAppointmentReceiptByCodeAsync(code);
                if (receipt == null) return NotFound();

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A5);
                        page.Margin(1.5f, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Arial).FontColor(Colors.Grey.Darken3));

                        page.Header().Column(col =>
                        {
                            col.Item().Text("Appointment Slip").FontSize(24).SemiBold().FontColor(Colors.Blue.Darken2);
                            col.Item().PaddingBottom(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        });

                        page.Content().Column(col =>
                        {
                            col.Spacing(10);
                            col.Item().Text($"Booking ID: {receipt.AppointmentCode}").SemiBold().FontColor(Colors.Grey.Darken4);

                            col.Item().Background(Colors.Grey.Lighten4).Padding(10).Column(inner =>
                            {
                                inner.Spacing(5);
                                inner.Item().Text($"Patient: {receipt.PatientName}");
                                inner.Item().Text($"Doctor: {receipt.DoctorName}");
                                inner.Item().Text($"Date: {receipt.AppointmentDate.ToString("dddd, MMM dd, yyyy")}");
                                inner.Item().Text($"Time: {receipt.AppointmentTime.ToString("hh:mm tt")}").SemiBold();
                            });

                            col.Item().Text("Location Details:").SemiBold().FontColor(Colors.Grey.Darken4);
                            col.Item().Text(receipt.HospitalName);
                            col.Item().Text(receipt.Location);
                        });

                        page.Footer().AlignCenter().Text("Please arrive 15 minutes before your scheduled time.").FontSize(9).Italic();
                    });
                });

                return File(document.GeneratePdf(), "application/pdf", $"Appointment_{receipt.AppointmentCode}.pdf");
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard(string? searchQuery)
        {
            try
            {
                var viewModel = new PatientDashboardViewModel
                {
                    SearchQuery = searchQuery,
                    HasSearched = !string.IsNullOrWhiteSpace(searchQuery)
                };

                if (viewModel.HasSearched)
                {
                    var appointments = await _appointmentService.GetPatientAppointmentsAsync(searchQuery);

                    if (appointments != null && appointments.Any())
                    {
                        viewModel.UpcomingAppointments = appointments
                            .Where(a => a.Status == AppointmentStatus.Open.ToString())
                            .OrderBy(a => a.AppointmentDate)
                            .ToList();

                        viewModel.PastAppointments = appointments
                            .Where(a => a.Status != AppointmentStatus.Open.ToString())
                            .OrderByDescending(a => a.AppointmentDate)
                            .ToList();
                    }
                }

                ViewBag.SearchQuery = searchQuery;

                return View(viewModel);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpPost]
        public async Task<IActionResult> CancelAppointment(int appointmentId, string searchQuery)
        {
            try
            {
                var success = await _appointmentService.DeleteAppointmentAsync(appointmentId, searchQuery);

                if (success)
                {
                    TempData["SuccessMessage"] = "Appointment cancelled successfully. The slot is now open.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Could not cancel the appointment. It may have already been deleted.";
                }

                return RedirectToAction("Dashboard", new { searchQuery = searchQuery });
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }
    }
}