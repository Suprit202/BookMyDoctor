using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Service.DTO;
using BookMyDoctor.Service.DTOs;
using System.Threading.Tasks;

namespace BookMyDoctor.Service.Services.IServices
{
    public interface IAppointmentService
    {
        Task<string?> CreateAppointmentAsync(BookingRequestDTO dto);
        Task<PagedResultDTO<DashboardAppointmentDTO>> GetDoctorAppointmentsAsync(int userId, string? searchTerm, string? statusFilter, DateOnly? dateFilter, int pageNumber, int pageSize);
        Task<bool> UpdateAppointmentStatusAsync(int appointmentId, string statusName);
        Task<PagedResultDTO<DashboardAppointmentDTO>> GetAdminAppointmentsAsync(string? searchTerm, string? statusFilter, DateOnly? dateFilter, int pageNumber, int pageSize);
        Task<IEnumerable<AppointmentSummaryReportDTO>> GetMonthlySummaryReportAsync(int doctorId, int year, int month);
        Task<IEnumerable<AppointmentDetailedReportDTO>> GetMonthlyDetailedReportAsync(int doctorId, int year, int month);
        Task<IEnumerable<CountryCodeLookup>> GetCountryCodesAsync();
        Task<AppointmentReceiptDTO?> GetAppointmentReceiptByCodeAsync(string code);
        Task<DoctorDailyStatsDTO> GetDoctorDailyStatsAsync(int doctorId);
        Task<IEnumerable<DashboardAppointmentDTO>> GetPatientAppointmentsAsync(string searchQuery);
        Task<bool> DeleteAppointmentAsync(int appointmentId, string searchQuery);
        Task AutoCancelPastAppointmentsAsync(int doctorId);
    }
}