using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Service.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookMyDoctor.Service.Services.IServices
{
    public interface IDoctorService
    {
        Task<DoctorBookingDTO?> GetDoctorBookingDetailsAsync(int doctorId, DateTime date);
        Task<IEnumerable<DoctorCardDTO>> GetAllActiveDoctorsAsync(int? hospitalId = null, int? departmentId = null, int? specializationId = null);
        Task<DoctorSearchFiltersDTO> GetSearchFiltersAsync();
        Task<Doctor?> GetDoctorByUserIdAsync(int userId);
        Task<IEnumerable<DoctorLeaveDTO>> GetUpcomingLeavesAsync(int doctorId);
        Task<(bool Success, string Message)> AddLeaveAsync(int doctorId, DateOnly date, int currentUserId);
        Task<bool> RemoveLeaveAsync(int leaveId, int doctorId, int currentUserId);
    }
}