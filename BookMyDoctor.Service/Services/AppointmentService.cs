using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Repository.Repositories.IRepository;
using BookMyDoctor.Service.DTO;
using BookMyDoctor.Service.DTOs;
using BookMyDoctor.Service.Enum;
using BookMyDoctor.Service.Services.IServices;
using BookMyDoctor.Service.Services.ServicesBase;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BookMyDoctor.Service.Services
{
    public class AppointmentService : ServiceBase, IAppointmentService
    {
        private readonly IGenericRepository<Appointment> _appointmentRepo;
        private readonly IGenericRepository<StatusLookup> _statusRepo;
        private readonly IGenericRepository<Hospital> _hospitalRepo;
        private readonly IGenericRepository<Doctor> _doctorRepo;
        private readonly IGenericRepository<CountryCodeLookup> _countryCodeRepo;

        public AppointmentService(
            IGenericRepository<Appointment> appointmentRepo,
            IGenericRepository<StatusLookup> statusRepo,
            IGenericRepository<Hospital> hospitalRepo,
            IGenericRepository<Doctor> docotorRepo,
            IGenericRepository<CountryCodeLookup> countryCodeRepo
            )
            
        {
            _appointmentRepo = appointmentRepo;
            _statusRepo = statusRepo;
            _hospitalRepo = hospitalRepo;
            _doctorRepo = docotorRepo;
            _countryCodeRepo = countryCodeRepo;
        }

        public async Task<string?> CreateAppointmentAsync(BookingRequestDTO dto)
        {
            try
            {
                var targetDate = DateOnly.FromDateTime(dto.AppointmentDate);
                var targetTime = TimeOnly.Parse(dto.AppointmentTime);

                var existingAppointments = await _appointmentRepo.FindAsync(a =>
                    a.DoctorId == dto.DoctorId &&
                    a.AppointmentDate == targetDate &&
                    a.AppointmentTime == targetTime);

                if (existingAppointments.Any())
                {
                    return null;
                }

                var statuses = await _statusRepo.FindAsync(s => s.Name == "Open");
                var openStatusId = statuses.FirstOrDefault()?.Id ?? 1;
                var hospitals = await _hospitalRepo.GetAllAsync();
                var hospitalId = hospitals.FirstOrDefault()?.Id ?? 1;
                string uniqueCode = $"BMD-{dto.AppointmentDate:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";

                var appointment = new Appointment
                {
                    AppointmentCode = uniqueCode,
                    DoctorId = dto.DoctorId,
                    HospitalId = hospitalId,
                    AppointmentDate = targetDate,
                    AppointmentTime = targetTime,
                    PatientName = dto.PatientName,
                    PatientEmail = dto.PatientEmail,
                    PatientPhoneNumber = dto.PatientPhoneNumber,
                    CountryCodeId = dto.CountryCodeId,
                    Remarks = dto.Remarks,
                    StatusId = openStatusId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    CreatedBy = 1,
                    UpdatedBy = 1
                };

                await _appointmentRepo.AddAsync(appointment);
                return uniqueCode;
            }
            catch (Exception erroe)
            {
                HandleError(erroe);
                throw;
            }
        }

        public async Task<PagedResultDTO<DashboardAppointmentDTO>> GetDoctorAppointmentsAsync(int userId, string? searchTerm, string? statusFilter, DateOnly? dateFilter, int pageNumber, int pageSize)
        {
            try
            {
                var doctors = await _doctorRepo.FindAsync(d => d.UserId == userId);
                var doctor = doctors.FirstOrDefault();

                if (doctor == null)
                {
                    return new PagedResultDTO<DashboardAppointmentDTO>
                    {
                        Items = new List<DashboardAppointmentDTO>(),
                        TotalItems = 0,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }

                var query = await _appointmentRepo.FindAsync(
                    a => a.DoctorId == doctor.Id,
                    a => a.Status
                );

                if (!string.IsNullOrWhiteSpace(statusFilter))
                {
                    query = query.Where(a => a.Status.Name == statusFilter);
                }

                if (dateFilter.HasValue)
                {
                    query = query.Where(a => a.AppointmentDate == dateFilter.Value);
                }

                query = query.OrderBy(a => a.AppointmentDate)
                     .ThenBy(a => a.AppointmentTime);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(a =>
                        a.PatientName.ToLower().Contains(searchTerm) ||
                        a.AppointmentCode.ToLower().Contains(searchTerm)
                    );
                }

                var totalItems = query.Count();

                var pagedItems = query
                        .OrderBy(a => a.AppointmentDate)
                        .ThenBy(a => a.AppointmentTime)
                        .Skip((pageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .Select(a => new DashboardAppointmentDTO
                        {
                            AppointmentId = a.Id,
                            AppointmentCode = a.AppointmentCode,
                            PatientName = a.PatientName,
                            DoctorName = doctor.DoctorName,
                            AppointmentDate = a.AppointmentDate,
                            AppointmentTime = a.AppointmentTime,
                            Status = a.Status.Name,
                            Remarks = a.Remarks
                        }).ToList();

                return new PagedResultDTO<DashboardAppointmentDTO>
                {
                    Items = pagedItems,
                    TotalItems = totalItems,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<bool> UpdateAppointmentStatusAsync(int appointmentId, string statusName)
        {
            try
            {
                var appointment = await _appointmentRepo.GetByIdAsync(appointmentId);
                if (appointment == null) return false;

                var statuses = await _statusRepo.FindAsync(s => s.Name == statusName);
                var targetStatus = statuses.FirstOrDefault();

                if (targetStatus == null) return false;

                appointment.StatusId = targetStatus.Id;
                appointment.UpdatedAt = DateTime.Now;
                await _appointmentRepo.UpdateAsync(appointment);

                return true;
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<PagedResultDTO<DashboardAppointmentDTO>> GetAdminAppointmentsAsync(string? searchTerm, string? statusFilter, DateOnly? dateFilter, int pageNumber, int pageSize)
        {
            try
            {
                var query = await _appointmentRepo.FindAsync(
                    a => true,
                    a => a.Doctor, a => a.Status
                );

                if (!string.IsNullOrWhiteSpace(statusFilter))
                {
                    query = query.Where(a => a.Status.Name == statusFilter);
                }

                if (dateFilter.HasValue)
                {
                    query = query.Where(a => a.AppointmentDate == dateFilter.Value);
                }

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(a =>
                        a.PatientName.ToLower().Contains(searchTerm) ||
                        a.AppointmentCode.ToLower().Contains(searchTerm)
                    );
                }

                var totalItems = query.Count();

                var pagedItems = query
                    .OrderByDescending(a => a.AppointmentDate)
                    .ThenByDescending(a => a.AppointmentTime)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(a => new DashboardAppointmentDTO
                    {
                        AppointmentId = a.Id,
                        AppointmentCode = a.AppointmentCode,
                        PatientName = a.PatientName,
                        DoctorName = a.Doctor.DoctorName,
                        AppointmentDate = a.AppointmentDate,
                        AppointmentTime = a.AppointmentTime,
                        Status = a.Status.Name,
                        Remarks = a.Remarks
                    }).ToList();

                return new PagedResultDTO<DashboardAppointmentDTO>
                {
                    Items = pagedItems,
                    TotalItems = totalItems,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<IEnumerable<AppointmentSummaryReportDTO>> GetMonthlySummaryReportAsync(int doctorId, int year, int month)
        {
            try
            {
                var startDate = new DateOnly(year, month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var appointments = await _appointmentRepo.FindAsync(
                    a => a.DoctorId == doctorId && a.AppointmentDate >= startDate && a.AppointmentDate <= endDate,
                    a => a.Status
                );

                var report = appointments
                    .GroupBy(a => a.AppointmentDate)
                    .Select(g => new AppointmentSummaryReportDTO
                    {
                        Date = g.Key,
                        TotalAppointments = g.Count(),
                        ClosedCount = g.Count(a => a.Status.Name == AppointmentStatus.Closed.ToString()),
                        CancelledCount = g.Count(a => a.Status.Name == AppointmentStatus.Cancelled.ToString())
                    })
                    .OrderBy(r => r.Date)
                    .ToList();

                return report;
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<IEnumerable<AppointmentDetailedReportDTO>> GetMonthlyDetailedReportAsync(int doctorId, int year, int month)
        {
            try
            {
                var startDate = new DateOnly(year, month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                var appointments = await _appointmentRepo.FindAsync(
                    a => a.DoctorId == doctorId && a.AppointmentDate >= startDate && a.AppointmentDate <= endDate,
                    a => a.Status
                );

                var report = appointments
                    .OrderBy(a => a.AppointmentDate)
                    .ThenBy(a => a.AppointmentTime)
                    .Select(a => new AppointmentDetailedReportDTO
                    {
                        Date = a.AppointmentDate,
                        PatientName = a.PatientName,
                        Status = a.Status.Name
                    })
                    .ToList();

                return report;
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<AppointmentReceiptDTO?> GetAppointmentReceiptByCodeAsync(string code)
        {
            try
            {
                var appointemnts = await _appointmentRepo.FindAsync(
                    a => a.AppointmentCode == code,
                    a => a.Doctor,
                    a => a.Hospital
                );

                var appointment = appointemnts.FirstOrDefault();
                if (appointment == null) return null;

                return new AppointmentReceiptDTO
                {
                    AppointmentCode = appointment.AppointmentCode,
                    PatientName = appointment.PatientName,
                    DoctorName = appointment.Doctor.DoctorName,
                    HospitalName = appointment.Hospital.Name,
                    Location = appointment.Hospital.Location,
                    AppointmentDate = appointment.AppointmentDate,
                    AppointmentTime = appointment.AppointmentTime
                };
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<IEnumerable<CountryCodeLookup>> GetCountryCodesAsync()
        {
            try
            {
                return await _countryCodeRepo.GetAllAsync();
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<DoctorDailyStatsDTO> GetDoctorDailyStatsAsync(int doctorId)
        {
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Today);

                var todaysAppointments = await _appointmentRepo.FindAsync(
                    a => a.DoctorId == doctorId && a.AppointmentDate == today,
                    a => a.Status
                );

                return new DoctorDailyStatsDTO
                {
                    TotalToday = todaysAppointments.Count(),
                    CompletedToday = todaysAppointments.Count(a => a.Status.Name == AppointmentStatus.Closed.ToString()),
                    PendingToday = todaysAppointments.Count(a => a.Status.Name == AppointmentStatus.Open.ToString())
                };
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<IEnumerable<DashboardAppointmentDTO>> GetPatientAppointmentsAsync(string searchQuery)
        {
            try
            {
                searchQuery = searchQuery.Trim().ToLower();

                var query = await _appointmentRepo.FindAsync(
                    a => a.PatientEmail.ToLower() == searchQuery || a.AppointmentCode.ToLower() == searchQuery,
                    a => a.Doctor,
                    a => a.Status
                );

                return query
                    .OrderByDescending(a => a.AppointmentDate)
                    .ThenByDescending(a => a.AppointmentTime)
                    .Select(a => new DashboardAppointmentDTO
                    {
                        AppointmentId = a.Id,
                        AppointmentCode = a.AppointmentCode,
                        PatientName = a.PatientName,
                        DoctorName = a.Doctor.DoctorName,
                        AppointmentDate = a.AppointmentDate,
                        AppointmentTime = a.AppointmentTime,
                        Status = a.Status.Name,
                        Remarks = a.Remarks
                    }).ToList();
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<bool> DeleteAppointmentAsync(int appointmentId, string searchQuery)
        {
            try
            {
                searchQuery = searchQuery.Trim().ToLower();

                var existingAppts = await _appointmentRepo.FindAsync(
                    a => a.Id == appointmentId &&
                        (a.PatientEmail.ToLower() == searchQuery || a.AppointmentCode.ToLower() == searchQuery)
                );

                var appointmentToDelete = existingAppts.FirstOrDefault();

                if (appointmentToDelete == null) return false;

                await _appointmentRepo.DeleteAsync(appointmentToDelete.Id);
                return true;
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task AutoCancelPastAppointmentsAsync(int doctorId)
        {
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var openStatuses = await _statusRepo.FindAsync(s => s.Name == AppointmentStatus.Open.ToString());
                var openStatusId = openStatuses.FirstOrDefault()?.Id;

                var cancelledStatuses = await _statusRepo.FindAsync(s => s.Name == AppointmentStatus.Cancelled.ToString());
                var cancelledStatusId = cancelledStatuses.FirstOrDefault()?.Id;

                if (openStatusId == null || cancelledStatusId == null) return;

                var staleAppointments = await _appointmentRepo.FindAsync(
                    a => a.DoctorId == doctorId &&
                         a.AppointmentDate < today &&
                         a.StatusId == openStatusId
                );

                if (staleAppointments != null && staleAppointments.Any())
                {
                    foreach (var appt in staleAppointments)
                    {
                        appt.StatusId = cancelledStatusId.Value;
                        appt.UpdatedAt = DateTime.Now;

                        appt.Remarks = string.IsNullOrEmpty(appt.Remarks)
                            ? "System: Auto-cancelled (No action taken by doctor)"
                            : appt.Remarks + " [System: Auto-cancelled]";

                        await _appointmentRepo.UpdateAsync(appt);
                    }
                }
            }
            catch (Exception error)
            {
                HandleError(error);
                throw; 
            }
        }

    }
}