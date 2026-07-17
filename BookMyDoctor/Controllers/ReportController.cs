using BookMyDoctor.Constants;
using BookMyDoctor.Filters;
using BookMyDoctor.Models;
using BookMyDoctor.Service.DTOs;
using BookMyDoctor.Service.Services.IServices;
using BookMyDoctor.UI.Controllers.ControllerBase;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Security.Claims;

namespace BookMyDoctor.Controllers
{
    [TypeFilter(typeof(RoleAuthorizeFilter), Arguments = new object[] { "Doctor" })]
    public class ReportController : AppControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IDoctorService _doctorService; 

        public ReportController(IAppointmentService appointmentService, IDoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? month, int? year)
        {
            try
            {
                var targetMonth = month ?? DateTime.Today.Month;
                var targetYear = year ?? DateTime.Today.Year;

                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return RedirectToAction("Login", "Account");
                }

                var doctor = await _doctorService.GetDoctorByUserIdAsync(userId);

                var viewModel = new ReportDashboardViewModel
                {
                    SelectedMonth = targetMonth,
                    SelectedYear = targetYear,
                    CurrentYear = DateTime.Today.Year,
                    Months = AppConstants.Months
                };

                if (doctor != null)
                {
                    viewModel.SummaryReport = await _appointmentService.GetMonthlySummaryReportAsync(doctor.Id, targetYear, targetMonth);
                    viewModel.DetailedReport = await _appointmentService.GetMonthlyDetailedReportAsync(doctor.Id, targetYear, targetMonth);
                }

                return View(viewModel);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GeneratePdf(string type, int month, int year)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId)) return Unauthorized();
                var doctor = await _doctorService.GetDoctorByUserIdAsync(userId);
                if (doctor == null) return NotFound();

                IEnumerable<AppointmentSummaryReportDTO> summaryData = null!;
                IEnumerable<AppointmentDetailedReportDTO> detailedData = null!;

                if (type == "summary")
                {
                    summaryData = await _appointmentService.GetMonthlySummaryReportAsync(doctor.Id, year, month);
                }
                else
                {
                    detailedData = await _appointmentService.GetMonthlyDetailedReportAsync(doctor.Id, year, month);
                }

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Arial));

                        page.Header().Element(compose =>
                        {
                            compose.Row(row =>
                            {
                                row.RelativeItem().Column(col =>
                                {
                                    col.Item().Text($"Book My Doctor - Performance Report").FontSize(20).SemiBold().FontColor(Colors.Blue.Darken2);
                                    col.Item().Text($"Doctor: {doctor.DoctorName}");
                                    col.Item().Text($"Period: {new DateTime(year, month, 1):MMMM yyyy}");
                                    col.Item().Text($"Report Type: {(type == "summary" ? "Appointment Summary" : "Detailed Patient List")}");
                                });
                            });
                        });

                        page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                        {
                            if (type == "summary" && summaryData != null)
                            {
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingBottom(5).Text("Date").SemiBold();
                                        header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingBottom(5).Text("Total Appointments").SemiBold();
                                        header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingBottom(5).Text("Closed").SemiBold();
                                        header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingBottom(5).Text("Cancelled").SemiBold();
                                    });

                                    foreach (var item in summaryData)
                                    {
                                        table.Cell().PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Text(item.Date.ToString("MMM dd, yyyy"));
                                        table.Cell().PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Text(item.TotalAppointments.ToString());
                                        table.Cell().PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Text(item.ClosedCount.ToString());
                                        table.Cell().PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Text(item.CancelledCount.ToString());
                                    }
                                });
                            }
                            else if (type != "summary" && detailedData != null)
                            {
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn();
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn();
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingBottom(5).Text("Date").SemiBold();
                                        header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingBottom(5).Text("Patient Name").SemiBold();
                                        header.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingBottom(5).Text("Status").SemiBold();
                                    });

                                    foreach (var item in detailedData)
                                    {
                                        table.Cell().PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Text(item.Date.ToString("MMM dd, yyyy"));
                                        table.Cell().PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Text(item.PatientName);
                                        var statusColor = item.Status == "Closed" ? Colors.Green.Darken2 : (item.Status == "Cancelled" ? Colors.Red.Darken2 : Colors.Blue.Darken2);
                                        table.Cell().PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Text(item.Status).FontColor(statusColor);
                                    }
                                });
                            }
                        });

                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                            x.Span(" of ");
                            x.TotalPages();
                        });
                    });
                });

                var pdfBytes = document.GeneratePdf();
                var fileName = $"Report_{type}_{month}_{year}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception error)
            {
                HandleError(error);
                return ServerError();
            }
        }
    }
}