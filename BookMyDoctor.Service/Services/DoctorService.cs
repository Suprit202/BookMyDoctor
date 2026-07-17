using AutoMapper;
using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Repository.Repositories.IRepository;
using BookMyDoctor.Service.DTO;
using BookMyDoctor.Service.Services.IServices;
using BookMyDoctor.Service.Services.ServicesBase;
using BookMyDoctor.Service.Enum;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookMyDoctor.Service.Services
{
    public class DoctorService : ServiceBase, IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Appointment> _appointmentRepository; 
        private readonly IGenericRepository<DoctorLeave> _doctorLeaveRepo;
        private readonly IGenericRepository<Hospital> _hospitalRepo;
        private readonly IGenericRepository<DepartmentLookup> _departmentRepo;
        private readonly IGenericRepository<SpecializationLookup> _specializationRepo;
        private readonly IGenericRepository<StatusLookup> _statusLookupRepo;
        private readonly IDoctorRepository _doctorNonGenericRepository;
        private readonly IMapper _mapper;

        public DoctorService(
            IGenericRepository<Doctor> doctorRepository,
            IGenericRepository<Appointment> appointmentRepository,
            IGenericRepository<DoctorLeave> doctorLeaveRepo,
            IGenericRepository<Hospital> hospitalRepo,
            IGenericRepository<DepartmentLookup> departmentRepo,
            IGenericRepository<SpecializationLookup> specializationRepo,
            IGenericRepository<StatusLookup> statusLookupRepo, 
            IDoctorRepository doctorNonGenericRepository,
            IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _appointmentRepository = appointmentRepository;
            _doctorLeaveRepo = doctorLeaveRepo;
            _hospitalRepo = hospitalRepo;
            _departmentRepo = departmentRepo;
            _specializationRepo = specializationRepo;
            _statusLookupRepo = statusLookupRepo; 
            _doctorNonGenericRepository = doctorNonGenericRepository;
            _mapper = mapper;
        }

        public async Task<DoctorBookingDTO?> GetDoctorBookingDetailsAsync(int doctorId, DateTime date)
        {
            try
            {
                var doctor = await _doctorRepository.GetByIdAsync(doctorId);

                if (doctor == null) return null;

                var targetDate = DateOnly.FromDateTime(date);

                var leaves = await _doctorLeaveRepo.FindAsync(l => l.DoctorId == doctorId && l.LeaveDate == targetDate);

                if (leaves.Any())
                {
                    return new DoctorBookingDTO
                    {
                        Doctor = doctor,
                        SelectedDate = date,
                        AvailableSlots = new List<SlotAvailabilityDTO>(),
                        IsOnLeave = true
                    };
                }

                var appointmentsOnThisDate = await _appointmentRepository.FindAsync(a =>
                    a.DoctorId == doctorId &&
                    a.AppointmentDate == targetDate &&
                    a.Status.Name != AppointmentStatus.Cancelled.ToString());

                var bookedTimesForThisDate = appointmentsOnThisDate
                    .Select(a => a.AppointmentTime)
                    .ToList();

                var allSlots = new List<SlotAvailabilityDTO>();
                var currentTime = doctor.DayStartTime;
                var isToday = targetDate == DateOnly.FromDateTime(DateTime.Now);
                var currentTimeRightNow = TimeOnly.FromDateTime(DateTime.Now);

                while (currentTime < doctor.DayEndTime)
                {
                    bool hasPassed = isToday && currentTime <= currentTimeRightNow;

                    allSlots.Add(new SlotAvailabilityDTO
                    {
                        Time = currentTime.ToString("hh:mm tt"),
                        IsBooked = bookedTimesForThisDate.Contains(currentTime),
                        IsPast = hasPassed
                    });

                    currentTime = currentTime.AddMinutes(doctor.AppointmentSlotTime);
                }

                return new DoctorBookingDTO
                {
                    Doctor = doctor,
                    SelectedDate = date,
                    AvailableSlots = allSlots
                };
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<IEnumerable<DoctorCardDTO>> GetAllActiveDoctorsAsync(int? hospitalId = null, int? departmentId = null, int? specializationId = null)
        {
            try
            {
                var query = _doctorNonGenericRepository.GetDoctorsWithFullDetailsAsync();

                if (hospitalId.HasValue && hospitalId.Value > 0)
                {
                    query = query.Where(d => d.User != null &&
                                             d.User.UserHospitalMappings.Any(m => m.HospitalId == hospitalId.Value));
                }

                if (departmentId.HasValue && departmentId.Value > 0)
                {
                    query = query.Where(d => d.User != null &&
                                             d.User.UserDesignations.Any(m => m.DepartmentId == departmentId.Value));
                }

                if (specializationId.HasValue && specializationId.Value > 0)
                {
                    query = query.Where(d => d.User != null &&
                                             d.User.UserDesignations.Any(m => m.SpecializationId == specializationId.Value));
                }

                return await query.Select(d => new DoctorCardDTO
                {
                    Id = d.Id,
                    DoctorName = d.DoctorName,
                    DayStartTime = d.DayStartTime,
                    DayEndTime = d.DayEndTime,
                    AppointmentSlotTime = d.AppointmentSlotTime,
                    Departments = d.User.UserDesignations
                        .Select(ud => ud.Department.Name)
                        .Distinct()
                        .ToList(),

                    Specializations = d.User.UserDesignations
                        .Select(ud => ud.Specialization.Name)
                        .Distinct()
                        .ToList()
                }).ToListAsync();
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<DoctorSearchFiltersDTO> GetSearchFiltersAsync()
        {
            try
            {
                return new DoctorSearchFiltersDTO
                {
                    Hospitals = await _hospitalRepo.GetAllAsync(),
                    Departments = await _departmentRepo.GetAllAsync(),
                    Specializations = await _specializationRepo.GetAllAsync()
                };
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<Doctor?> GetDoctorByUserIdAsync(int userId)
        {
            try
            {
                var doctors = await _doctorRepository.FindAsync(d => d.UserId == userId);
                return doctors.FirstOrDefault();
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<IEnumerable<DoctorLeaveDTO>> GetUpcomingLeavesAsync(int doctorId)
        {
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Today);

                var leaves = await _doctorLeaveRepo.FindAsync(
                    l => l.DoctorId == doctorId && l.LeaveDate >= today
                );

                var orderedLeaves = leaves.OrderBy(l => l.LeaveDate).ToList();

                return _mapper.Map<IEnumerable<DoctorLeaveDTO>>(orderedLeaves);
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<(bool Success, string Message)> AddLeaveAsync(int doctorId, DateOnly date, int currentUserId)
        {
            try
            {
                if (date < DateOnly.FromDateTime(DateTime.Today))
                    return (false, "You cannot apply for leave in the past.");

                var existingLeave = await _doctorLeaveRepo.FindAsync(l => l.DoctorId == doctorId && l.LeaveDate == date);
                if (existingLeave.Any())
                    return (false, "You are already marked as on leave for this date.");

                var openStatus = (await _statusLookupRepo.FindAsync(s => s.Name == "Open")).FirstOrDefault();
                var cancelledStatus = (await _statusLookupRepo.FindAsync(s => s.Name == "Cancelled")).FirstOrDefault();

                if (openStatus != null && cancelledStatus != null)
                {
                    var appointmentsToCancel = await _appointmentRepository.FindAsync(
                        a => a.DoctorId == doctorId && a.AppointmentDate == date && a.StatusId == openStatus.Id
                    );

                    string systemTag = "[System: Leave]";

                    foreach (var appt in appointmentsToCancel)
                    {
                        appt.StatusId = cancelledStatus.Id;
                        appt.Remarks = string.IsNullOrWhiteSpace(appt.Remarks) ? systemTag : appt.Remarks + " " + systemTag;

                        appt.UpdatedAt = DateTime.Now;
                        appt.UpdatedBy = currentUserId;
                        await _appointmentRepository.UpdateAsync(appt);
                    }
                }

                var leave = new DoctorLeave
                {
                    DoctorId = doctorId,
                    LeaveDate = date,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    CreatedBy = currentUserId,
                    UpdatedBy = currentUserId
                };

                await _doctorLeaveRepo.AddAsync(leave);

                return (true, "Leave added successfully. Existing appointments have been safely put on hold.");
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<bool> RemoveLeaveAsync(int leaveId, int doctorId, int currentUserId)
        {
            try
            {
                var leaves = await _doctorLeaveRepo.FindAsync(l => l.Id == leaveId && l.DoctorId == doctorId);
                var leave = leaves.FirstOrDefault();

                if (leave == null) return false;

                var openStatus = (await _statusLookupRepo.FindAsync(s => s.Name == "Open")).FirstOrDefault();
                var cancelledStatus = (await _statusLookupRepo.FindAsync(s => s.Name == "Cancelled")).FirstOrDefault();

                if (openStatus != null && cancelledStatus != null)
                {
                    string systemTag = "[System: Leave]";

                    var appointmentsToReopen = await _appointmentRepository.FindAsync(
                        a => a.DoctorId == doctorId &&
                             a.AppointmentDate == leave.LeaveDate &&
                             a.StatusId == cancelledStatus.Id &&
                             a.Remarks != null && a.Remarks.Contains(systemTag)
                    );

                    foreach (var appt in appointmentsToReopen)
                    {
                        appt.StatusId = openStatus.Id;

                        appt.Remarks = (appt.Remarks ?? "").Replace(" " + systemTag, "").Replace(systemTag, "");

                        appt.UpdatedAt = DateTime.Now;
                        appt.UpdatedBy = currentUserId;
                        await _appointmentRepository.UpdateAsync(appt);
                    }
                }

                await _doctorLeaveRepo.DeleteAsync(leave.Id);
                return true;
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }
    }

}